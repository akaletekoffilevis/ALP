using Alp.Ingestion.Domain.Entities;
using Alp.Ingestion.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Alp.Ingestion.Presentation.Controllers;

[ApiController]
[Route("api/v1")]
public class IngestionController : ControllerBase
{
    private readonly IngestionDbContext _db;
    private readonly ILogger<IngestionController> _logger;

    public IngestionController(IngestionDbContext db, ILogger<IngestionController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpPost("audit/events")]
    public async Task<IActionResult> IngestSingle([FromBody] JsonElement evt)
    {
        var result = await ProcessEvent(evt, null);
        return result;
    }

    [HttpGet("audit/receipts/{receiptId:guid}")]
    public async Task<IActionResult> GetReceipt(Guid receiptId)
    {
        var record = await _db.Records.FindAsync(receiptId);
        if (record is null) return NotFound();
        return Ok(new
        {
            receiptId = record.Id,
            eventId = record.EventId,
            status = record.Status,
            receivedAt = record.ReceivedAt,
            rejectionReason = record.RejectionReason
        });
    }

    [HttpPost("audit/events/batch")]
    public async Task<IActionResult> IngestBatch([FromBody] BatchRequest req)
    {
        var results = new List<object>();
        foreach (var evt in req.Events)
        {
            var r = await ProcessEvent(evt, null);
            results.Add(r is ObjectResult or ? (r as ObjectResult)?.Value! : new { status = "ERROR" });
        }
        return Accepted(new { results });
    }

    private async Task<IActionResult> ProcessEvent(JsonElement evt, Guid? batchId)
    {
        // Extract event id
        if (!evt.TryGetProperty("id", out var idProp) || idProp.GetString() is not { } eventIdStr)
            return BadRequest(new { code = "AUDIT_EVENT_INVALID", message = "Missing event id." });

        var eventId = Alp.Ingestion.Domain.EventIdHelper.ToGuid(eventIdStr);

        // Extract application id from authenticated context (header) - for MVP use a default
        var appIdStr = Request.Headers["X-Application-Id"].FirstOrDefault() ?? "00000000-0000-0000-0000-000000000001";
        if (!Guid.TryParse(appIdStr, out var appId))
            appId = Guid.NewGuid();

        var tenantIdStr = Request.Headers["X-Tenant-Id"].FirstOrDefault() ?? "00000000-0000-0000-0000-000000000001";
        if (!Guid.TryParse(tenantIdStr, out var tenantId))
            tenantId = Guid.NewGuid();

        // Idempotency check
        var existing = await _db.IdempotencyKeys.FirstOrDefaultAsync(k => k.ApplicationId == appId && k.EventId == eventId);
        if (existing is not null)
        {
            return Accepted(new { receiptId = (Guid?)null, eventId = eventIdStr, status = "DUPLICATE", receivedAt = DateTime.UtcNow });
        }

        // Validate basic schema
        if (!evt.TryGetProperty("type", out _) || !evt.TryGetProperty("time", out _))
        {
            var rejected = new RejectedEvent { EventId = eventId, ApplicationId = appId, Reason = "Missing required fields (type, time)." };
            _db.RejectedEvents.Add(rejected);
            await _db.SaveChangesAsync();
            return BadRequest(new { code = "AUDIT_EVENT_INVALID", message = "Missing required fields." });
        }

        var payloadJson = evt.GetRawText();

        // Transaction: record + idempotency + outbox
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var record = new IngestionRecord
            {
                EventId = eventId,
                TenantId = tenantId,
                ApplicationId = appId,
                BatchId = batchId,
                Status = "ACCEPTED",
                PayloadJson = payloadJson
            };
            _db.Records.Add(record);

            _db.IdempotencyKeys.Add(new IdempotencyKey
            {
                ApplicationId = appId,
                EventId = eventId,
                Status = "ACCEPTED"
            });

            var msgId = Guid.NewGuid();
            _db.OutboxMessages.Add(new OutboxMessage
            {
                EventId = eventId,
                EventType = "audit.event.accepted",
                PayloadJson = JsonSerializer.Serialize(new
                {
                    messageId = msgId,
                    eventId = eventIdStr,
                    eventType = "audit.event.accepted",
                    schemaVersion = "1.0",
                    occurredAt = DateTime.UtcNow,
                    producer = "alp-ingestion-service",
                    correlationId = evt.TryGetProperty("data", out var d) && d.TryGetProperty("correlationId", out var c) ? c.GetString() : null,
                    data = new { eventId = eventIdStr, tenantId = tenantId.ToString(), applicationId = appId.ToString(), payload = evt }
                })
            });

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Accepted(new
            {
                receiptId = record.Id,
                eventId = eventIdStr,
                status = "ACCEPTED",
                receivedAt = record.ReceivedAt
            });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            _logger.LogError(ex, "Ingestion failed for event {EventId}", eventIdStr);
            return StatusCode(503, new { code = "INGESTION_FAILED", message = "Service unavailable." });
        }
    }
}

public record BatchRequest(List<JsonElement> Events);