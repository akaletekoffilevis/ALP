using Alp.Ingestion.Domain.Entities;
using Alp.Ingestion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("IngestionDb")
    ?? "Host=localhost;Port=5432;Database=alp_ingestion;Username=alp;Password=alp";

builder.Services.AddDbContext<IngestionDbContext>(options =>
    options.UseNpgsql(connectionString));

// RabbitMQ
builder.Services.AddSingleton<IConnectionFactory>(_ => new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost",
    Port = int.Parse(builder.Configuration["RabbitMQ:Port"] ?? "5672"),
    UserName = builder.Configuration["RabbitMQ:Username"] ?? "alp",
    Password = builder.Configuration["RabbitMQ:Password"] ?? "alp",
    VirtualHost = builder.Configuration["RabbitMQ:VirtualHost"] ?? "/alp"
});

builder.Services.AddHostedService<OutboxPublisher>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "ingestion" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IngestionDbContext>();
    db.Database.Migrate();
}

app.Run();

public class OutboxPublisher : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IConnectionFactory _factory;
    private readonly ILogger<OutboxPublisher> _logger;

    public OutboxPublisher(IServiceProvider sp, IConnectionFactory factory, ILogger<OutboxPublisher> logger)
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
                var db = scope.ServiceProvider.GetRequiredService<IngestionDbContext>();
                var pending = await db.OutboxMessages
                    .Where(m => m.Status == "PENDING")
                    .OrderBy(m => m.CreatedAt)
                    .Take(50)
                    .ToListAsync(stoppingToken);

                if (pending.Count > 0)
                {
                    using var conn = await _factory.CreateConnectionAsync(stoppingToken);
                    using var channel = await conn.CreateChannelAsync(cancellationToken: stoppingToken);
                    await channel.ExchangeDeclareAsync("alp.audit", ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);

                    foreach (var msg in pending)
                    {
                        var body = Encoding.UTF8.GetBytes(msg.PayloadJson);
                        var props = new BasicProperties { Persistent = true, ContentType = "application/json" };
                        await channel.BasicPublishAsync("alp.audit", "audit.event.accepted", false, props, body, stoppingToken);
                        msg.Status = "PUBLISHED";
                        msg.PublishedAt = DateTime.UtcNow;
                    }
                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox publisher error");
            }
            await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
        }
    }
}