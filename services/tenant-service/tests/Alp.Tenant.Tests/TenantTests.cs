using Alp.Tenant.Domain.Entities;
using Alp.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Alp.Tenant.Tests;

public class TenantTests
{
    private TenantDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<TenantDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TenantDbContext(options);
    }

    [Fact]
    public async Task Organization_Created()
    {
        using var db = CreateDb();
        var org = new Organization { Name = "Entreprise A", Slug = "entreprise-a" };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();

        var saved = await db.Organizations.FirstAsync();
        Assert.Equal("Entreprise A", saved.Name);
        Assert.Equal("ACTIVE", saved.Status);
    }

    [Fact]
    public async Task Project_Created_InOrganization()
    {
        using var db = CreateDb();
        var org = new Organization { Name = "Org", Slug = "org" };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();

        var project = new Project { OrganizationId = org.Id, Name = "Project1", Slug = "project1" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var saved = await db.Projects.Include(p => p.Organization).FirstAsync();
        Assert.Equal("Project1", saved.Name);
        Assert.Equal(org.Id, saved.OrganizationId);
    }

    [Fact]
    public async Task Application_Created_InProject()
    {
        using var db = CreateDb();
        var org = new Organization { Name = "Org", Slug = "org" };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();
        var project = new Project { OrganizationId = org.Id, Name = "Project1", Slug = "project1" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var app = new Application { ProjectId = project.Id, Name = "Billing API", Technology = ".NET" };
        db.Applications.Add(app);
        await db.SaveChangesAsync();

        var saved = await db.Applications.Include(a => a.Project).FirstAsync();
        Assert.Equal("Billing API", saved.Name);
        Assert.Equal(".NET", saved.Technology);
    }

    [Fact]
    public async Task Membership_Added()
    {
        using var db = CreateDb();
        var org = new Organization { Name = "Org", Slug = "org" };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();

        var membership = new Membership { OrganizationId = org.Id, UserId = Guid.NewGuid(), Role = "Admin" };
        db.Memberships.Add(membership);
        await db.SaveChangesAsync();

        var saved = await db.Memberships.FirstAsync();
        Assert.Equal("Admin", saved.Role);
        Assert.Equal("ACTIVE", saved.Status);
    }

    [Fact]
    public async Task Environment_Created()
    {
        using var db = CreateDb();
        var org = new Organization { Name = "Org", Slug = "org" };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();
        var project = new Project { OrganizationId = org.Id, Name = "Project1", Slug = "project1" };
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        var app = new Application { ProjectId = project.Id, Name = "App1", Technology = ".NET" };
        db.Applications.Add(app);
        await db.SaveChangesAsync();

        var env = new ProjectEnvironment { ApplicationId = app.Id, Name = "Production" };
        db.Environments.Add(env);
        await db.SaveChangesAsync();

        var saved = await db.Environments.FirstAsync();
        Assert.Equal("Production", saved.Name);
        Assert.Equal("ACTIVE", saved.Status);
    }
}