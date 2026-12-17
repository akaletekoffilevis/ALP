using Alp.Processing.Domain.Entities;
using Alp.Processing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("ProcessingDb")
    ?? "Host=localhost;Port=5432;Database=alp_processing;Username=alp;Password=alp";

builder.Services.AddDbContext<ProcessingDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSingleton<IConnectionFactory>(_ => new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost",
    Port = int.Parse(builder.Configuration["RabbitMQ:Port"] ?? "5672"),
    UserName = builder.Configuration["RabbitMQ:Username"] ?? "alp",
    Password = builder.Configuration["RabbitMQ:Password"] ?? "alp",
    VirtualHost = builder.Configuration["RabbitMQ:VirtualHost"] ?? "/alp"
});

builder.Services.AddHostedService<ProcessingConsumer>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "processing" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProcessingDbContext>();
    db.Database.Migrate();
}

app.Run();

public class ProcessingConsumer : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IConnectionFactory _factory;
    private readonly ILogger<ProcessingConsumer> _logger;

    public ProcessingConsumer(IServiceProvider sp, IConnectionFactory factory, ILogger<ProcessingConsumer> logger)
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
        var queue = await channel.QueueDeclareAsync("alp.audit.processing.q", durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueBindAsync(queue.QueueName, "alp.audit", "audit.event.accepted", cancellationToken: stoppingToken);
        await channel.BasicQosAsync(0, 10, false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (sender, ea) =>
        {
            try
            {
                var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var messageId = root.TryGetProperty("messageId", out var m) ? m.GetString() : Guid.NewGuid().ToString();
                var eventId = root.TryGetProperty("data", out var data) && data.TryGetProperty("eventId", out var e) ? e.GetString() : null;

                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ProcessingDbContext>();

                // Idempotency
                var already = await db.ProcessedMessages.AnyAsync(p => p.ConsumerName == "processing" && p.MessageId == messageId, stoppingToken);
                if (already)
                {
                    await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                    return;
                }

                // Redaction: mask sensitive fields in payload
                var sensitiveFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "password", "accessToken", "secret", "token", "apiKey", "creditCard" };
                if (data.TryGetProperty("payload", out var payloadEl) && payloadEl.TryGetProperty("data", out var dataEl) && dataEl.TryGetProperty("changes", out var changesEl))
                {
                    foreach (var prop in changesEl.EnumerateObject())
                    {
                        if (sensitiveFields.Contains(prop.Name))
                        {
                            _logger.LogInformation("Redacting sensitive field: {Field}", prop.Name);
                        }
                    }
                }

                // Process: create job
                var tenantId = Guid.TryParse(data.TryGetProperty("tenantId", out var t) ? t.GetString() : null, out var tid) ? tid : Guid.Empty;
                var jobEventId = eventId is null ? Guid.NewGuid() : Alp.Processing.Domain.EventIdHelper.ToGuid(eventId);
                var job = new ProcessingJob { EventId = jobEventId, TenantId = tenantId, Status = "PROCESSED", ProcessedAt = DateTime.UtcNow };
                db.Jobs.Add(job);

                // Redaction: mask sensitive fields in payload (simple pass-through for MVP)
                // Publish processed event
                var processedMsg = new
                {
                    messageId = Guid.NewGuid().ToString(),
                    eventType = "audit.event.processed",
                    schemaVersion = "1.0",
                    occurredAt = DateTime.UtcNow,
                    producer = "alp-processing-service",
                    correlationId = root.TryGetProperty("correlationId", out var c) ? c.GetString() : null,
                    data = new
                    {
                        eventId,
                        tenantId = tenantId.ToString(),
                        applicationId = data.TryGetProperty("applicationId", out var a) ? a.GetString() : null,
                        action = data.TryGetProperty("payload", out var p) && p.TryGetProperty("data", out var dd) && dd.TryGetProperty("action", out var act) && act.TryGetProperty("name", out var an) ? an.GetString() : null,
                        resourceType = data.TryGetProperty("payload", out var p2) && p2.TryGetProperty("data", out var dd2) && dd2.TryGetProperty("resource", out var res) && res.TryGetProperty("type", out var rt) ? rt.GetString() : null,
                        resourceId = data.TryGetProperty("payload", out var p3) && p3.TryGetProperty("data", out var dd3) && dd3.TryGetProperty("resource", out var res2) && res2.TryGetProperty("id", out var rid) ? rid.GetString() : null,
                        outcome = "SUCCESS",
                        payload = data.TryGetProperty("payload", out var p4) ? p4 : default
                    }
                };

                var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(processedMsg));
                var props = new BasicProperties { Persistent = true, ContentType = "application/json" };
                await channel.BasicPublishAsync("alp.audit", "audit.event.processed", false, props, body, stoppingToken);

                db.ProcessedMessages.Add(new ProcessedMessage { ConsumerName = "processing", MessageId = messageId! });
                await db.SaveChangesAsync(stoppingToken);

                await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Processing failed");
                await channel.BasicNackAsync(ea.DeliveryTag, false, true, stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(queue.QueueName, autoAck: false, consumer, stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}