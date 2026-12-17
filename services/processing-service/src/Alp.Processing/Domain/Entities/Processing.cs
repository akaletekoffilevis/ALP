namespace Alp.Processing.Domain.Entities;

public class ProcessingJob
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid TenantId { get; set; }
    public string Status { get; set; } = "RECEIVED"; // RECEIVED, PROCESSED, FAILED
    public string? Error { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
}

public class ProcessedMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ConsumerName { get; set; } = string.Empty;
    public string MessageId { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}