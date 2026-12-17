using Alp.Tenant.Domain.Entities;
using Alp.Tenant.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alp.Tenant.Presentation.Controllers;

[ApiController]
[Route("api/v1/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly TenantDbContext _db;
    public OrganizationsController(TenantDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrgRequest req)
    {
        var org = new Organization { Name = req.Name, Slug = req.Slug ?? req.Name.ToLower().Replace(" ", "-") };
        _db.Organizations.Add(org);
        await _db.SaveChangesAsync();
        return Created($"/api/v1/organizations/{org.Id}", org);
    }

    [HttpGet]
    public async Task<IActionResult> List() =>
        Ok(await _db.Organizations.Where(o => o.Status == "ACTIVE").ToListAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var org = await _db.Organizations.Include(o => o.Projects).Include(o => o.Memberships).FirstOrDefaultAsync(o => o.Id == id);
        return org is null ? NotFound() : Ok(org);
    }

    [HttpPost("{id:guid}/members")]
    public async Task<IActionResult> AddMember(Guid id, [FromBody] AddMemberRequest req)
    {
        var org = await _db.Organizations.FindAsync(id);
        if (org is null) return NotFound();
        var membership = new Membership { OrganizationId = id, UserId = req.UserId, Role = req.Role ?? "Viewer" };
        _db.Memberships.Add(membership);
        await _db.SaveChangesAsync();
        return Created($"/api/v1/organizations/{id}/members/{membership.Id}", membership);
    }

    [HttpGet("{id:guid}/members")]
    public async Task<IActionResult> ListMembers(Guid id) =>
        Ok(await _db.Memberships.Where(m => m.OrganizationId == id).ToListAsync());

    [HttpDelete("{id:guid}/members/{userId:guid}")]
    public async Task<IActionResult> RemoveMember(Guid id, Guid userId)
    {
        var m = await _db.Memberships.FirstOrDefaultAsync(x => x.OrganizationId == id && x.UserId == userId);
        if (m is null) return NotFound();
        _db.Memberships.Remove(m);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record AddMemberRequest(Guid UserId, string? Role);

public record CreateOrgRequest(string Name, string? Slug);

[ApiController]
[Route("api/v1/projects")]
public class ProjectsController : ControllerBase
{
    private readonly TenantDbContext _db;
    public ProjectsController(TenantDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest req)
    {
        var project = new Project { OrganizationId = req.OrganizationId, Name = req.Name, Slug = req.Slug ?? req.Name.ToLower().Replace(" ", "-"), Description = req.Description };
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
        return Created($"/api/v1/projects/{project.Id}", project);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? organizationId)
    {
        var q = _db.Projects.AsQueryable();
        if (organizationId.HasValue) q = q.Where(p => p.OrganizationId == organizationId.Value);
        return Ok(await q.ToListAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await _db.Projects.Include(x => x.Applications).FirstOrDefaultAsync(x => x.Id == id);
        return p is null ? NotFound() : Ok(p);
    }
}

public record CreateProjectRequest(Guid OrganizationId, string Name, string? Slug, string? Description);