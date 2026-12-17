using Alp.Query.Domain.Entities;
using Alp.Query.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Alp.Query.Presentation.Controllers;

[ApiController]
[Route("api/v1/audit")]
public class AuditEventsController : ControllerBase
{
    private readonly QueryDbContext _db;
    public AuditEventsController(QueryDbContext db) => _db = db;

    [HttpGet("events")]
    public async Task<IActionResult> Search(
        [FromQuery] Guid? projectId,
        [FromQuery] Guid? applicationId,
        [FromQuery] string? actorId,
        [FromQuery] string? action,
        [FromQuery] string? resourceType,
        [FromQuery] string? resourceId,
        [FromQuery] string? outcome,
        [FromQuery] string? correlationId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var q = _db.Projections.AsQueryable();
        if (projectId.HasValue) q = q.Where(e => e.ProjectId == projectId.Value);
        if (applicationId.HasValue) q = q.Where(e => e.ApplicationId == applicationId.Value);
        if (!string.IsNullOrEmpty(actorId)) q = q.Where(e => e.ActorId == actorId);
        if (!string.IsNullOrEmpty(action)) q = q.Where(e => e.Action == action);
        if (!string.IsNullOrEmpty(resourceType)) q = q.Where(e => e.ResourceType == resourceType);
        if (!string.IsNullOrEmpty(resourceId)) q = q.Where(e => e.ResourceId == resourceId);
        if (!string.IsNullOrEmpty(outcome)) q = q.Where(e => e.Outcome == outcome);
        if (!string.IsNullOrEmpty(correlationId)) q = q.Where(e => e.CorrelationId == correlationId);
        if (from.HasValue) q = q.Where(e => e.OccurredAt >= from.Value);
        if (to.HasValue) q = q.Where(e => e.OccurredAt <= to.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(e => e.OccurredAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        return Ok(new { items, page, pageSize, totalItems = total, totalPages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet("events/{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var e = await _db.Projections.FindAsync(id);
        return e is null ? NotFound() : Ok(e);
    }

    [HttpGet("resources/{resourceType}/{resourceId}/history")]
    public async Task<IActionResult> ResourceHistory(string resourceType, string resourceId)
    {
        var items = await _db.Projections
            .Where(e => e.ResourceType == resourceType && e.ResourceId == resourceId)
            .OrderBy(e => e.OccurredAt)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("actors/{actorId}/history")]
    public async Task<IActionResult> ActorHistory(string actorId)
    {
        var items = await _db.Projections
            .Where(e => e.ActorId == actorId)
            .OrderByDescending(e => e.OccurredAt)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("correlations/{correlationId}")]
    public async Task<IActionResult> Correlation(string correlationId)
    {
        var items = await _db.Projections
            .Where(e => e.CorrelationId == correlationId)
            .OrderBy(e => e.OccurredAt)
            .ToListAsync();
        return Ok(items);
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] string format = "JSON", [FromQuery] Guid? projectId = null, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        var q = _db.Projections.AsQueryable();
        if (projectId.HasValue) q = q.Where(e => e.ProjectId == projectId.Value);
        if (from.HasValue) q = q.Where(e => e.OccurredAt >= from.Value);
        if (to.HasValue) q = q.Where(e => e.OccurredAt <= to.Value);

        var items = await q.OrderByDescending(e => e.OccurredAt).ToListAsync();

        if (format.ToUpper() == "CSV")
        {
            var sb = new StringBuilder();
            sb.AppendLine("id,action,actorId,resourceType,resourceId,outcome,occurredAt,correlationId");
            foreach (var e in items)
            {
                sb.AppendLine($"{e.Id},{e.Action},{e.ActorId},{e.ResourceType},{e.ResourceId},{e.Outcome},{e.OccurredAt:O},{e.CorrelationId}");
            }
            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "audit-export.csv");
        }

        return Ok(new { items, totalItems = items.Count, exportedAt = DateTime.UtcNow });
    }
}