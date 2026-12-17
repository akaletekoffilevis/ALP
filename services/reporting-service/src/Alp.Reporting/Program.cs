using Alp.Reporting.Domain.Entities;
using Alp.Reporting.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpClient("query", c => c.BaseAddress = new Uri(builder.Configuration["QueryService:Url"] ?? "http://query-service:8080/"));

var connectionString = builder.Configuration.GetConnectionString("ReportingDb")
    ?? "Host=localhost;Port=5432;Database=alp_reporting;Username=alp;Password=alp";

builder.Services.AddDbContext<ReportingDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddHostedService<ReportGenerator>();

var app = builder.Build();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "reporting" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
    db.Database.Migrate();
}

app.Run();

public class ReportGenerator : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly IHttpClientFactory _httpFactory;
    private readonly ILogger<ReportGenerator> _logger;

    public ReportGenerator(IServiceProvider sp, IHttpClientFactory httpFactory, ILogger<ReportGenerator> logger)
    {
        _sp = sp;
        _httpFactory = httpFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
                var pending = await db.Reports.Where(r => r.Status == "PENDING").OrderBy(r => r.CreatedAt).Take(5).ToListAsync(stoppingToken);

                foreach (var report in pending)
                {
                    report.Status = "PROCESSING";
                    await db.SaveChangesAsync(stoppingToken);

                    try
                    {
                        var http = _httpFactory.CreateClient("query");
                        var filters = string.IsNullOrEmpty(report.FiltersJson) ? new Dictionary<string, string>() : JsonSerializer.Deserialize<Dictionary<string, string>>(report.FiltersJson) ?? new();
                        var qs = string.Join("&", filters.Select(kv => $"{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
                        var url = $"api/v1/audit/events?{qs}&pageSize=10000";

                        var response = await http.GetAsync(url, stoppingToken);
                        var json = await response.Content.ReadAsStringAsync(stoppingToken);

                        // Generate file
                        var dir = Path.Combine(Path.GetTempPath(), "alp-reports");
                        Directory.CreateDirectory(dir);
                        var fileName = $"report_{report.Id}.{report.Format.ToLower()}";
                        var filePath = Path.Combine(dir, fileName);

                        if (report.Format == "CSV")
                        {
                            // Simple CSV from JSON
                            using var doc = JsonDocument.Parse(json);
                            var items = doc.RootElement.GetProperty("items");
                            var sb = new StringBuilder();
                            sb.AppendLine("id,action,actorId,resourceType,resourceId,outcome,occurredAt");
                            foreach (var item in items.EnumerateArray())
                            {
                                sb.AppendLine($"{item.GetProperty("id")},{item.GetProperty("action")},{item.GetProperty("actorId")},{item.GetProperty("resourceType")},{item.GetProperty("resourceId")},{item.GetProperty("outcome")},{item.GetProperty("occurredAt")}");
                            }
                            await File.WriteAllTextAsync(filePath, sb.ToString(), stoppingToken);
                        }
                        else
                        {
                            await File.WriteAllTextAsync(filePath, json, stoppingToken);
                        }

                        report.Status = "COMPLETED";
                        report.FilePath = filePath;
                        report.CompletedAt = DateTime.UtcNow;
                    }
                    catch (Exception ex)
                    {
                        report.Status = "FAILED";
                        report.Error = ex.Message;
                        report.CompletedAt = DateTime.UtcNow;
                        _logger.LogError(ex, "Report generation failed for {ReportId}", report.Id);
                    }
                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Report generator error");
            }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}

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
        if (!System.IO.File.Exists(r.FilePath)) return NotFound(new { message = "File not found." });
        var bytes = await System.IO.File.ReadAllBytesAsync(r.FilePath);
        var contentType = r.Format == "CSV" ? "text/csv" : r.Format == "PDF" ? "application/pdf" : "application/json";
        return File(bytes, contentType, Path.GetFileName(r.FilePath));
    }
}

public record CreateReportRequest(Guid TenantId, string Name, string Format, object? Filters, bool IncludeIntegrityProof = false, Guid RequestedBy = default);