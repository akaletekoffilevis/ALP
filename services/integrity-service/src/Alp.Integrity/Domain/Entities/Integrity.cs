namespace Alp.Integrity.Domain.Entities;

public class IntegrityRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid ProjectId { get; set; }
    public string HashAlgorithm { get; set; } = "SHA-256";
    public string EventHash { get; set; } = string.Empty;
    public string? PreviousHash { get; set; }
    public Guid? BatchId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class IntegrityCheckpoint
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Guid? BatchId { get; set; }
    public string MerkleRoot { get; set; } = string.Empty;
    public string Signature { get; set; } = string.Empty;
    public string SignatureAlgorithm { get; set; } = "HMAC-SHA256";
    public string KeyId { get; set; } = "dev-key";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ExternalAnchorReference { get; set; }
}

public class VerificationJob
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public string Status { get; set; } = "PENDING"; // PENDING, VALID, INVALID, ERROR
    public string? Result { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}