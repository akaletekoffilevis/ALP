namespace Alp.Ingestion.Domain.Entities;

public class IngestionBatch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid ApplicationId { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public int EventCount { get; set; }
    public int AcceptedCount { get; set; }
    public int RejectedCount { get; set; }
    public string Status { get; set; } = "RECEIVED";
}

public class IngestionRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid TenantId { get; set; }
    public Guid ApplicationId { get; set; }
    public Guid? BatchId { get; set; }
    public IngestionBatch? Batch { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "RECEIVED"; // RECEIVED, ACCEPTED, REJECTED, PERSISTED
    public string? RejectionReason { get; set; }
    public string? MessageId { get; set; }
    public string PayloadJson { get; set; } = string.Empty;
}

public class IdempotencyKey
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public Guid EventId { get; set; }
    public DateTime FirstSeenAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "ACCEPTED";
}

public class RejectedEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? EventId { get; set; }
    public Guid ApplicationId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? PayloadJson { get; set; }
    public DateTime RejectedAt { get; set; } = DateTime.UtcNow;
}

public class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public string Status { get; set; } = "PENDING"; // PENDING, PUBLISHED, FAILED
}