using Alp.Policy.Domain.Entities;
using Alp.Policy.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("PolicyDb")
    ?? "Host=localhost;Port=5432;Database=alp_policy;Username=alp;Password=alp";

builder.Services.AddDbContext<PolicyDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "policy" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PolicyDbContext>();
    db.Database.Migrate();
}

app.Run();

[ApiController]
[Route("api/v1/policies")]
public class PoliciesController : ControllerBase
{
    private readonly PolicyDbContext _db;
    public PoliciesController(PolicyDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePolicyRequest req)
    {
        var policy = new AuditPolicy
        {
            TenantId = req.TenantId,
            ProjectId = req.ProjectId,
            Name = req.Name,
            CaptureAuthentication = req.CaptureAuthentication,
            CaptureEntityChanges = req.CaptureEntityChanges,
            CaptureBusinessActions = req.CaptureBusinessActions,
            MaskSensitiveFields = req.MaskSensitiveFields,
            RetentionDays = req.RetentionDays,
            RedactedFields = req.RedactedFields ?? "password,accessToken,secret,token"
        };
        _db.Policies.Add(policy);
        await _db.SaveChangesAsync();
        return Created($"/api/v1/policies/{policy.Id}", policy);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? projectId) =>
        Ok(await (projectId.HasValue
            ? _db.Policies.Where(p => p.ProjectId == projectId.Value).ToListAsync()
            : _db.Policies.ToListAsync()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await _db.Policies.FindAsync(id);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePolicyRequest req)
    {
        var p = await _db.Policies.FindAsync(id);
        if (p is null) return NotFound();
        p.Name = req.Name ?? p.Name;
        p.CaptureAuthentication = req.CaptureAuthentication ?? p.CaptureAuthentication;
        p.CaptureEntityChanges = req.CaptureEntityChanges ?? p.CaptureEntityChanges;
        p.CaptureBusinessActions = req.CaptureBusinessActions ?? p.CaptureBusinessActions;
        p.MaskSensitiveFields = req.MaskSensitiveFields ?? p.MaskSensitiveFields;
        p.RetentionDays = req.RetentionDays ?? p.RetentionDays;
        p.Status = req.Status ?? p.Status;
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(p);
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
    {
        var p = await _db.Policies.FindAsync(id);
        if (p is null) return NotFound();
        p.Status = "ACTIVE";
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(p);
    }
}

public record CreatePolicyRequest(Guid? TenantId, Guid? ProjectId, string Name, bool CaptureAuthentication = true, bool CaptureEntityChanges = true, bool CaptureBusinessActions = true, bool MaskSensitiveFields = true, int RetentionDays = 365, string? RedactedFields = null);
public record UpdatePolicyRequest(string? Name, bool? CaptureAuthentication, bool? CaptureEntityChanges, bool? CaptureBusinessActions, bool? MaskSensitiveFields, int? RetentionDays, string? Status);