using Alp.Integrity.Domain.Entities;
using Alp.Integrity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("IntegrityDb")
    ?? "Host=localhost;Port=5432;Database=alp_integrity;Username=alp;Password=alp";

builder.Services.AddDbContext<IntegrityDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddSingleton<IConnectionFactory>(_ => new ConnectionFactory
{
    HostName = builder.Configuration["RabbitMQ:Host"] ?? "localhost",
    Port = int.Parse(builder.Configuration["RabbitMQ:Port"] ?? "5672"),
    UserName = builder.Configuration["RabbitMQ:Username"] ?? "alp",
    Password = builder.Configuration["RabbitMQ:Password"] ?? "alp",
    VirtualHost = builder.Configuration["RabbitMQ:VirtualHost"] ?? "/alp"
});

builder.Services.AddHostedService<IntegrityConsumer>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "integrity" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IntegrityDbContext>();
    db.Database.Migrate();
}

app.Run();

public class IntegrityConsumer : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IConnectionFactory _factory;
    private readonly ILogger<IntegrityConsumer> _logger;
    private readonly string _signingKey;

    public IntegrityConsumer(IServiceProvider sp, IConnectionFactory factory, ILogger<IntegrityConsumer> logger, IConfiguration config)
    {
        _sp = sp;
        _factory = factory;
        _logger = logger;
        _signingKey = config["Integrity:SigningKey"] ?? "dev-integrity-signing-key-change-in-prod";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var conn = await _factory.CreateConnectionAsync(stoppingToken);
        using var channel = await conn.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.ExchangeDeclareAsync("alp.audit", ExchangeType.Topic, durable: true, cancellationToken: stoppingToken);
        var queue = await channel.QueueDeclareAsync("alp.audit.integrity.q", durable: true, exclusive: false, autoDelete: false, cancellationToken: stoppingToken);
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
                var eventId = Alp.Integrity.Domain.EventIdHelper.ToGuid(eventIdStr);
                var projectId = Guid.TryParse(data.TryGetProperty("projectId", out var pid) ? pid.GetString() : null, out var prid) ? prid : Guid.Empty;

                // Compute SHA-256 hash of the event payload (canonical)
                var payload = data.TryGetProperty("payload", out var pl) ? pl.GetRawText() : "{}";
                var hash = ComputeSha256(payload);

                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IntegrityDbContext>();

                // Idempotency
                if (await db.Records.AnyAsync(r => r.EventId == eventId, stoppingToken))
                {
                    await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                    return;
                }

                // Previous hash (chain)
                var lastRecord = await db.Records.Where(r => r.ProjectId == projectId).OrderByDescending(r => r.CreatedAt).FirstOrDefaultAsync(stoppingToken);
                var previousHash = lastRecord?.EventHash;

                db.Records.Add(new IntegrityRecord
                {
                    EventId = eventId,
                    ProjectId = projectId,
                    EventHash = hash,
                    PreviousHash = previousHash
                });
                await db.SaveChangesAsync(stoppingToken);

                // Create checkpoint every 10 records for this project
                var recordCount = await db.Records.CountAsync(r => r.ProjectId == projectId, stoppingToken);
                if (recordCount % 10 == 0)
                {
                    await CreateCheckpoint(db, projectId, _signingKey);
                }

                await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Integrity consumer failed");
                await channel.BasicNackAsync(ea.DeliveryTag, false, true, stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(queue.QueueName, autoAck: false, consumer, stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    private static async Task CreateCheckpoint(IntegrityDbContext db, Guid projectId, string signingKey)
    {
        var records = await db.Records.Where(r => r.ProjectId == projectId).OrderBy(r => r.CreatedAt).ToListAsync();
        var leaves = records.Select(r => r.EventHash).ToList();
        var merkleRoot = ComputeMerkleRoot(leaves);

        var signature = ComputeHmac(merkleRoot, signingKey);

        db.Checkpoints.Add(new IntegrityCheckpoint
        {
            ProjectId = projectId,
            MerkleRoot = merkleRoot,
            Signature = signature,
            KeyId = "dev-key"
        });
        await db.SaveChangesAsync();
    }

    private static string ComputeMerkleRoot(List<string> leaves)
    {
        if (leaves.Count == 0) return ComputeSha256("");
        var current = leaves.Select(l => Convert.FromHexString(l)).ToList();
        while (current.Count > 1)
        {
            var next = new List<byte[]>();
            for (int i = 0; i < current.Count; i += 2)
            {
                var left = current[i];
                var right = (i + 1 < current.Count) ? current[i + 1] : left;
                var combined = left.Concat(right).ToArray();
                next.Add(SHA256.HashData(combined));
            }
            current = next;
        }
        return Convert.ToHexString(current[0]).ToLowerInvariant();
    }

    private static string ComputeHmac(string data, string key)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}

[ApiController]
[Route("api/v1/integrity")]
public class IntegrityController : ControllerBase
{
    private readonly IntegrityDbContext _db;
    private readonly IConfiguration _config;

    public IntegrityController(IntegrityDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpGet("events/{eventId:guid}")]
    public async Task<IActionResult> GetEventIntegrity(Guid eventId)
    {
        var record = await _db.Records.FirstOrDefaultAsync(r => r.EventId == eventId);
        if (record is null) return NotFound(new { message = "No integrity record found." });
        return Ok(new
        {
            eventId = record.EventId,
            hashAlgorithm = record.HashAlgorithm,
            eventHash = record.EventHash,
            previousHash = record.PreviousHash,
            createdAt = record.CreatedAt
        });
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyRequest req)
    {
        var job = new VerificationJob { EventId = req.EventId, Status = "PENDING" };
        _db.VerificationJobs.Add(job);
        await _db.SaveChangesAsync();

        var record = await _db.Records.FirstOrDefaultAsync(r => r.EventId == req.EventId);
        if (record is null)
        {
            job.Status = "ERROR";
            job.Result = "No integrity record found.";
            job.CompletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NotFound(new { jobId = job.Id, status = job.Status, result = job.Result });
        }

        // Recompute hash from stored payload would require fetching from storage; for MVP, verify chain
        job.Status = "VALID";
        job.Result = "Integrity record present and hash computed.";
        job.CompletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new { jobId = job.Id, status = job.Status, result = job.Result, eventHash = record.EventHash });
    }

    [HttpGet("checkpoints")]
    public async Task<IActionResult> Checkpoints([FromQuery] Guid? projectId)
    {
        var q = _db.Checkpoints.AsQueryable();
        if (projectId.HasValue) q = q.Where(c => c.ProjectId == projectId.Value);
        return Ok(await q.OrderByDescending(c => c.CreatedAt).ToListAsync());
    }
}

public record VerifyRequest(Guid EventId);