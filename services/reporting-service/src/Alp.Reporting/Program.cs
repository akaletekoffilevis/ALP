using Alp.Reporting.Domain.Entities;
using Alp.Reporting.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var connectionString = builder.Configuration.GetConnectionString("ReportingDb")
    ?? "Host=localhost;Port=5432;Database=alp_reporting;Username=alp;Password=alp";

builder.Services.AddDbContext<ReportingDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "reporting" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
    db.Database.Migrate();
}

app.Run();

[ApiController]
[Route("api/v1/reports")]
public class ReportsController : ControllerBase
{
    private readonly ReportingDbContext _db;
    public ReportsController(ReportingDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReportRequest req)
    {
        var report = new ReportRequest
        {
            TenantId = req.TenantId,
            Name = req.Name,
            Format = req.Format.ToUpper(),
            FiltersJson = req.Filters is null ? null : JsonSerializer.Serialize(req.Filters),
            IncludeIntegrityProof = req.IncludeIntegrityProof,
            RequestedBy = req.RequestedBy,
            Status = "PENDING"
        };
        _db.Reports.Add(report);
        await _db.SaveChangesAsync();
        return Accepted(new { reportId = report.Id, status = report.Status });
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? tenantId) =>
        Ok(await (tenantId.HasValue
            ? _db.Reports.Where(r => r.TenantId == tenantId.Value).OrderByDescending(r => r.CreatedAt).ToListAsync()
            : _db.Reports.OrderByDescending(r => r.CreatedAt).ToListAsync()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var r = await _db.Reports.FindAsync(id);
        return r is null ? NotFound() : Ok(r);
    }

    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id)
    {
        var r = await _db.Reports.FindAsync(id);
        if (r is null) return NotFound();
        if (r.Status != "COMPLETED" || r.FilePath is null) return BadRequest(new { message = "Report not ready." });
        return Ok(new { downloadUrl = r.FilePath, format = r.Format });
    }
}

public record CreateReportRequest(Guid TenantId, string Name, string Format, object? Filters, bool IncludeIntegrityProof = false, Guid RequestedBy = default);