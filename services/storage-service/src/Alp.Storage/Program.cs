using Alp.Storage.Domain.Entities;
using Alp.Storage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("StorageDb")
    ?? "Host=localhost;Port=5432;Database=alp_audit;Username=alp;Password=alp";

builder.Services.AddDbContext<StorageDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSingleton<IConnectionFactory>(_ => new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost",
    Port = int.Parse(builder.Configuration["RabbitMQ:Port"] ?? "5672"),
    UserName = builder.Configuration["RabbitMQ:Username"] ?? "alp",
    Password = builder.Configuration["RabbitMQ:Password"] ?? "alp",
    VirtualHost = builder.Configuration["RabbitMQ:VirtualHost"] ?? "/alp"
});

builder.Services.AddHostedService<StorageConsumer>();
builder.Services.AddHostedService<StorageOutboxPublisher>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "storage" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StorageDbContext>();
    db.Database.Migrate();
}

app.Run();

public class StorageConsumer : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IConnectionFactory _factory;
    private readonly ILogger<StorageConsumer> _logger;

    public StorageConsumer(IServiceProvider sp, IConnectionFactory factory, ILogger<StorageConsumer> logger)
    {
        _sp = sp;
        _factory = factory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var conn = await _factory.CreateConnectionAsync(stoppingToken);
        using var channel = await conn.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.ExchangeDeclareAsync("alp.audit", ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);
        var queue = await channel.QueueDeclareAsync("alp.audit.storage.q", durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueBindAsync(queue.QueueName, "alp.audit", "audit.event.processed", cancellationToken: stoppingToken);
        await channel.BasicQosAsync(0, 10, false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (sender, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var data = root.GetProperty("data");

                var eventIdStr = data.GetProperty("eventId").GetString() ?? Guid.NewGuid().ToString();
                var eventId = Alp.Storage.Domain.EventIdHelper.ToGuid(eventIdStr);
                var tenantId = Guid.TryParse(data.TryGetProperty("tenantId", out var t) ? t.GetString() : null, out var tid) ? tid : Guid.Empty;
                var projectId = Guid.TryParse(data.TryGetProperty("projectId", out var pid) ? pid.GetString() : null, out var prid) ? prid : Guid.Empty;
                var appId = Guid.TryParse(data.TryGetProperty("applicationId", out var aid) ? aid.GetString() : null, out var appid) ? appid : Guid.Empty;
                var action = data.TryGetProperty("action", out var act) ? act.GetString() ?? "UNKNOWN" : "UNKNOWN";
                var resourceType = data.TryGetProperty("resourceType", out var rt) ? rt.GetString() : null;
                var resourceId = data.TryGetProperty("resourceId", out var rid) ? rid.GetString() : null;
                var outcome = data.TryGetProperty("outcome", out var o) ? o.GetString() ?? "SUCCESS" : "SUCCESS";
                var occurredAt = DateTime.UtcNow;
                if (root.TryGetProperty("occurredAt", out var oa) && DateTime.TryParse(oa.GetString(), out var oat))
                    occurredAt = oat.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(oat, DateTimeKind.Utc) : oat.ToUniversalTime();

                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<StorageDbContext>();

                // Idempotency: skip if event already persisted
                if (await db.Events.AnyAsync(e => e.Id == eventId, stoppingToken))
                {
                    await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                    return;
                }

                using var tx = await db.Database.BeginTransactionAsync(stoppingToken);
                try
                {
                    var evt = new AuditEvent
                    {
                        Id = eventId,
                        TenantId = tenantId,
                        ProjectId = projectId,
                        ApplicationId = appId,
                        Action = action,
                        ResourceType = resourceType,
                        ResourceId = resourceId,
                        Outcome = outcome,
                        OccurredAt = occurredAt,
                        PayloadJson = data.TryGetProperty("payload", out var pl) ? pl.GetRawText() : "{}",
                        CorrelationId = root.TryGetProperty("correlationId", out var corr) ? corr.GetString() : null
                    };
                    db.Events.Add(evt);

                    // Store field-level changes
                    if (data.TryGetProperty("payload", out var payloadEl) && payloadEl.TryGetProperty("data", out var dataEl) && dataEl.TryGetProperty("changes", out var changesEl) && changesEl.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in changesEl.EnumerateObject())
                        {
                            db.Changes.Add(new AuditChange
                            {
                                EventId = eventId,
                                FieldName = prop.Name,
                                OldValue = prop.Value.TryGetProperty("old", out var oldV) ? oldV.ToString() : null,
                                NewValue = prop.Value.TryGetProperty("new", out var newV) ? newV.ToString() : null
                            });
                        }
                    }

                    // Outbox for audit.event.persisted
                    db.Outbox.Add(new StorageOutbox
                    {
                        EventId = eventId,
                        EventType = "audit.event.persisted",
                        PayloadJson = JsonSerializer.Serialize(new
                        {
                            messageId = Guid.NewGuid().ToString(),
                            eventId = eventIdStr,
                            eventType = "audit.event.persisted",
                            schemaVersion = "1.0",
                            occurredAt = DateTime.UtcNow,
                            producer = "alp-storage-service",
                            correlationId = evt.CorrelationId,
                            data = new
                            {
                                eventId = eventIdStr,
                                tenantId = tenantId.ToString(),
                                projectId = projectId.ToString(),
                                applicationId = appId.ToString(),
                                environment = evt.Environment,
                                actorId = evt.ActorId,
                                action = evt.Action,
                                resourceType = evt.ResourceType,
                                resourceId = evt.ResourceId,
                                outcome = evt.Outcome,
                                occurredAt = evt.OccurredAt,
                                correlationId = evt.CorrelationId,
                                payload = evt.PayloadJson,
                                persistedAt = DateTime.UtcNow,
                                storageReference = eventIdStr
                            }
                        })
                    });

                    await db.SaveChangesAsync(stoppingToken);
                    await tx.CommitAsync(stoppingToken);

                    await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                }
                catch
                {
                    await tx.RollbackAsync(stoppingToken);
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Storage consumer failed");
                await channel.BasicNackAsync(ea.DeliveryTag, false, true, stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(queue.QueueName, autoAck: false, consumer, stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}

public class StorageOutboxPublisher : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IConnectionFactory _factory;
    private readonly ILogger<StorageOutboxPublisher> _logger;

    public StorageOutboxPublisher(IServiceProvider sp, IConnectionFactory factory, ILogger<StorageOutboxPublisher> logger)
    {
        _sp = sp;
        _factory = factory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<StorageDbContext>();
                var pending = await db.Outbox.Where(m => m.Status == "PENDING").OrderBy(m => m.CreatedAt).Take(50).ToListAsync(stoppingToken);

                if (pending.Count > 0)
                {
                    using var conn = await _factory.CreateConnectionAsync(stoppingToken);
                    using var channel = await conn.CreateChannelAsync(cancellationToken: stoppingToken);
                    await channel.ExchangeDeclareAsync("alp.audit", ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);

                    foreach (var msg in pending)
                    {
                        var body = Encoding.UTF8.GetBytes(msg.PayloadJson);
                        var props = new BasicProperties { Persistent = true, ContentType = "application/json" };
                        await channel.BasicPublishAsync("alp.audit", "audit.event.persisted", false, props, body, stoppingToken);
                        msg.Status = "PUBLISHED";
                        msg.PublishedAt = DateTime.UtcNow;
                    }
                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Storage outbox publisher error");
            }
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
}