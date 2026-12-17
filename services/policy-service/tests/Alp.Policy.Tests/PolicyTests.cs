using Alp.Policy.Domain.Entities;
using Alp.Policy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Alp.Policy.Tests;

public class PolicyTests
{
    private PolicyDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<PolicyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new PolicyDbContext(options);
    }

    [Fact]
    public async Task Policy_Created_WithDefaults()
    {
        using var db = CreateDb();
        var policy = new AuditPolicy
        {
            Name = "Production Policy",
            TenantId = Guid.NewGuid(),
            CaptureAuthentication = true,
            CaptureEntityChanges = true,
            MaskSensitiveFields = true,
            RetentionDays = 365
        };
        db.Policies.Add(policy);
        await db.SaveChangesAsync();

        var saved = await db.Policies.FirstAsync();
        Assert.Equal("Production Policy", saved.Name);
        Assert.True(saved.CaptureAuthentication);
        Assert.True(saved.MaskSensitiveFields);
        Assert.Equal(365, saved.RetentionDays);
        Assert.Equal("DRAFT", saved.Status);
    }

    [Fact]
    public async Task Policy_Activated()
    {
        using var db = CreateDb();
        var policy = new AuditPolicy { Name = "Test", Status = "DRAFT" };
        db.Policies.Add(policy);
        await db.SaveChangesAsync();

        policy.Status = "ACTIVE";
        await db.SaveChangesAsync();

        var saved = await db.Policies.FirstAsync();
        Assert.Equal("ACTIVE", saved.Status);
    }

    [Fact]
    public async Task PolicyVersion_Stored()
    {
        using var db = CreateDb();
        var policy = new AuditPolicy { Name = "Test" };
        db.Policies.Add(policy);
        await db.SaveChangesAsync();

        db.Versions.Add(new PolicyVersion
        {
            PolicyId = policy.Id,
            Version = 1,
            ConfigurationJson = "{\"retentionDays\":365}"
        });
        await db.SaveChangesAsync();

        var v = await db.Versions.FirstAsync();
        Assert.Equal(1, v.Version);
        Assert.Contains("retentionDays", v.ConfigurationJson);
    }

    [Fact]
    public async Task MultiplePolicies_Stored()
    {
        using var db = CreateDb();
        db.Policies.Add(new AuditPolicy { Name = "Policy1" });
        db.Policies.Add(new AuditPolicy { Name = "Policy2" });
        await db.SaveChangesAsync();

        var count = await db.Policies.CountAsync();
        Assert.Equal(2, count);
    }
}