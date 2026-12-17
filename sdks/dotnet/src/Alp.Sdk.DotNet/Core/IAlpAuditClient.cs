namespace Alp.Sdk.DotNet.Core;

public interface IAlpAuditClient
{
    Task<AuditResult> LogAsync(Models.AuditEvent auditEvent, CancellationToken cancellationToken = default);
    Task<BatchAuditResult> LogBatchAsync(IEnumerable<Models.AuditEvent> events, CancellationToken cancellationToken = default);
    Task FlushAsync(CancellationToken cancellationToken = default);
}

public record AuditResult(bool Accepted, string? ReceiptId, string? EventId, string? Error);
public record BatchAuditResult(int Accepted, int Rejected, List<AuditResult> Results);