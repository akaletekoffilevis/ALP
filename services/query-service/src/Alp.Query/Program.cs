using Alp.Query.Domain.Entities;
using Alp.Query.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("QueryDb")
    ?? "Host=localhost;Port=5432;Database=alp_query;Username=alp;Password=alp";

builder.Services.AddDbContext<QueryDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSingleton<IConnectionFactory>(_ => new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost",
    Port = int.Parse(builder.Configuration["RabbitMQ:Port"] ?? "5672"),
    UserName = builder.Configuration["RabbitMQ:Username"] ?? "alp",
    Password = builder.Configuration["RabbitMQ:Password"] ?? "alp",
    VirtualHost = builder.Configuration["RabbitMQ:VirtualHost"] ?? "/alp"
});

builder.Services.AddHostedService<QueryConsumer>();

var app = builder.Build();

app.UseRouting();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "query" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<QueryDbContext>();
    db.Database.Migrate();
}

app.Run();

public class QueryConsumer : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IConnectionFactory _factory;
    private readonly ILogger<QueryConsumer> _logger;

    public QueryConsumer(IServiceProvider sp, IConnectionFactory factory, ILogger<QueryConsumer> logger)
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
        var queue = await channel.QueueDeclareAsync("alp.audit.query-projection.q", durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
        await channel.QueueBindAsync(queue.QueueName, "alp.audit", "audit.event.persisted", cancellationToken: stoppingToken);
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
                var eventId = Guid.TryParse(eventIdStr.Replace("evt_", ""), out var eid) ? eid : Guid.NewGuid();
                var tenantId = Guid.TryParse(data.TryGetProperty("tenantId", out var t) ? t.GetString() : null, out var tid) ? tid : Guid.Empty;
                var projectId = Guid.TryParse(data.TryGetProperty("projectId", out var pid) ? pid.GetString() : null, out var prid) ? prid : Guid.Empty;
                var appId = Guid.TryParse(data.TryGetProperty("applicationId", out var aid) ? aid.GetString() : null, out var appid) ? appid : Guid.Empty;
                var actorId = data.TryGetProperty("actorId", out var a) ? a.GetString() : null;
                var action = data.TryGetProperty("action", out var act) ? act.GetString() ?? "UNKNOWN" : "UNKNOWN";
                var resourceType = data.TryGetProperty("resourceType", out var rt) ? rt.GetString() : null;
                var resourceId = data.TryGetProperty("resourceId", out var rid) ? rid.GetString() : null;
                var outcome = data.TryGetProperty("outcome", out var o) ? o.GetString() ?? "SUCCESS" : "SUCCESS";
                var occurredAt = data.TryGetProperty("occurredAt", out var oa) && DateTime.TryParse(oa.GetString(), out var oat)
                    ? (oat.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(oat, DateTimeKind.Utc) : oat.ToUniversalTime())
                    : DateTime.UtcNow;
                var correlationId = data.TryGetProperty("correlationId", out var corr) ? corr.GetString() : null;
                var environment = data.TryGetProperty("environment", out var env) ? env.GetString() ?? "production" : "production";
                var payloadJson = data.TryGetProperty("payload", out var pl) ? pl.GetRawText() : "{}";

                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<QueryDbContext>();

                if (await db.Projections.AnyAsync(p => p.Id == eventId, stoppingToken))
                {
                    await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                    return;
                }

                db.Projections.Add(new AuditEventProjection
                {
                    Id = eventId,
                    TenantId = tenantId,
                    ProjectId = projectId,
                    ApplicationId = appId,
                    Environment = environment,
                    ActorId = actorId,
                    Action = action,
                    ResourceType = resourceType,
                    ResourceId = resourceId,
                    Outcome = outcome,
                    OccurredAt = occurredAt,
                    CorrelationId = correlationId,
                    PayloadJson = payloadJson
                });
                await db.SaveChangesAsync(stoppingToken);
                await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Query projection failed");
                await channel.BasicNackAsync(ea.DeliveryTag, false, true, stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(queue.QueueName, autoAck: false, consumer, stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}