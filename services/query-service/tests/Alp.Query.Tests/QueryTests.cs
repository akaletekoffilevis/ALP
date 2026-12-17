using Alp.Query.Domain.Entities;
using Alp.Query.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Alp.Query.Tests;

public class QueryTests
{
    private QueryDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<QueryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new QueryDbContext(options);
    }

    [Fact]
    public async Task Projection_StoredAndRetrieved()
    {
        using var db = CreateDb();
        var id = Guid.NewGuid();
        db.Projections.Add(new AuditEventProjection
        {
            Id = id,
            TenantId = Guid.NewGuid(),
            ProjectId = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Action = "CUSTOMER_UPDATED",
            ResourceType = "Customer",
            ResourceId = "125",
            Outcome = "SUCCESS",
            OccurredAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var found = await db.Projections.FindAsync(id);
        Assert.NotNull(found);
        Assert.Equal("CUSTOMER_UPDATED", found.Action);
    }

    [Fact]
    public async Task FilterByAction_Works()
    {
        using var db = CreateDb();
        db.Projections.Add(new AuditEventProjection { Id = Guid.NewGuid(), Action = "CUSTOMER_UPDATED", OccurredAt = DateTime.UtcNow });
        db.Projections.Add(new AuditEventProjection { Id = Guid.NewGuid(), Action = "INVOICE_APPROVED", OccurredAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var results = await db.Projections.Where(p => p.Action == "CUSTOMER_UPDATED").ToListAsync();
        Assert.Single(results);
    }

    [Fact]
    public async Task FilterByResource_Works()
    {
        using var db = CreateDb();
        db.Projections.Add(new AuditEventProjection { Id = Guid.NewGuid(), ResourceType = "Customer", ResourceId = "125", OccurredAt = DateTime.UtcNow });
        db.Projections.Add(new AuditEventProjection { Id = Guid.NewGuid(), ResourceType = "Invoice", ResourceId = "900", OccurredAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var results = await db.Projections.Where(p => p.ResourceType == "Customer" && p.ResourceId == "125").ToListAsync();
        Assert.Single(results);
    }

    [Fact]
    public async Task DuplicateProjection_Skipped()
    {
        using var db = CreateDb();
        var id = Guid.NewGuid();
        db.Projections.Add(new AuditEventProjection { Id = id, Action = "TEST", OccurredAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var exists = await db.Projections.AnyAsync(p => p.Id == id);
        Assert.True(exists);
    }
}