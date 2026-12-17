namespace Alp.Policy.Domain.Entities;

public class AuditPolicy
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? TenantId { get; set; }
    public Guid? ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public string Status { get; set; } = "DRAFT"; // DRAFT, ACTIVE, INACTIVE
    public bool CaptureAuthentication { get; set; } = true;
    public bool CaptureEntityChanges { get; set; } = true;
    public bool CaptureBusinessActions { get; set; } = true;
    public bool CaptureExceptions { get; set; } = false;
    public bool MaskSensitiveFields { get; set; } = true;
    public int RetentionDays { get; set; } = 365;
    public string RedactedFields { get; set; } = "password,accessToken,secret,token";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class PolicyVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PolicyId { get; set; }
    public AuditPolicy Policy { get; set; } = null!;
    public int Version { get; set; }
    public string ConfigurationJson { get; set; } = "{}";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}