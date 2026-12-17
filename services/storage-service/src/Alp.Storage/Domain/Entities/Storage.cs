namespace Alp.Storage.Domain.Entities;

public class AuditEvent
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid ApplicationId { get; set; }
    public string Environment { get; set; } = "production";
    public string? ActorId { get; set; }
    public string? ActorType { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? ResourceType { get; set; }
    public string? ResourceId { get; set; }
    public string Outcome { get; set; } = "SUCCESS";
    public string? Severity { get; set; }
    public DateTime OccurredAt { get; set; }
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public string? CausationId { get; set; }
    public int? PolicyVersion { get; set; }
    public string SchemaVersion { get; set; } = "1.0";
    public string PayloadJson { get; set; } = "{}";
    public string IntegrityStatus { get; set; } = "PENDING";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AuditChange
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public AuditEvent Event { get; set; } = null!;
    public string FieldName { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
}

public class StorageOutbox
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public string Status { get; set; } = "PENDING";
}