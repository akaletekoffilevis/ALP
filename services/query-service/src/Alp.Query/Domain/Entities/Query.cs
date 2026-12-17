namespace Alp.Query.Domain.Entities;

public class AuditEventProjection
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid ApplicationId { get; set; }
    public string Environment { get; set; } = "production";
    public string? ActorId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? ResourceType { get; set; }
    public string? ResourceId { get; set; }
    public string Outcome { get; set; } = "SUCCESS";
    public DateTime OccurredAt { get; set; }
    public string? CorrelationId { get; set; }
    public string PayloadJson { get; set; } = "{}";
    public DateTime ProjectedAt { get; set; } = DateTime.UtcNow;
}

public class ProjectionOffset
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ConsumerName { get; set; } = string.Empty;
    public string LastMessageId { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}