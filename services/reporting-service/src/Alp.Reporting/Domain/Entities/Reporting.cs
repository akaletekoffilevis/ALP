namespace Alp.Reporting.Domain.Entities;

public class ReportRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Format { get; set; } = "JSON"; // JSON, CSV, PDF
    public string Status { get; set; } = "PENDING"; // PENDING, PROCESSING, COMPLETED, FAILED
    public string? FiltersJson { get; set; }
    public bool IncludeIntegrityProof { get; set; }
    public Guid RequestedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? FilePath { get; set; }
    public string? Error { get; set; }
}