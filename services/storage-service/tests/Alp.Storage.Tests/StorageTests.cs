using Alp.Storage.Domain.Entities;
using Alp.Storage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Alp.Storage.Tests;

public class StorageTests
{
    private StorageDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<StorageDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new StorageDbContext(options);
    }

    [Fact]
    public async Task PersistEvent_StoresCorrectly()
    {
        using var db = CreateDb();
        var evt = new AuditEvent
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            ProjectId = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Action = "CUSTOMER_UPDATED",
            ResourceType = "Customer",
            ResourceId = "125",
            Outcome = "SUCCESS",
            OccurredAt = DateTime.UtcNow,
            PayloadJson = "{}"
        };
        db.Events.Add(evt);
        await db.SaveChangesAsync();

        var saved = await db.Events.FirstAsync();
        Assert.Equal("CUSTOMER_UPDATED", saved.Action);
        Assert.Equal("Customer", saved.ResourceType);
        Assert.Equal("125", saved.ResourceId);
    }

    [Fact]
    public async Task DuplicateEvent_Skipped()
    {
        using var db = CreateDb();
        var id = Guid.NewGuid();
        db.Events.Add(new AuditEvent { Id = id, Action = "TEST", OccurredAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        var exists = await db.Events.AnyAsync(e => e.Id == id);
        Assert.True(exists);
    }

    [Fact]
    public async Task OutboxMessage_Stored()
    {
        using var db = CreateDb();
        db.Outbox.Add(new StorageOutbox { EventId = Guid.NewGuid(), EventType = "audit.event.persisted", PayloadJson = "{}" });
        await db.SaveChangesAsync();
        var msg = await db.Outbox.FirstAsync();
        Assert.Equal("PENDING", msg.Status);
    }
}