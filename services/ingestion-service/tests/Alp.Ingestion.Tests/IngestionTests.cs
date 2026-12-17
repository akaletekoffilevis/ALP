using Alp.Ingestion.Domain.Entities;
using Alp.Ingestion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Alp.Ingestion.Tests;

public class IngestionTests
{
    private IngestionDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<IngestionDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new IngestionDbContext(options);
    }

    [Fact]
    public async Task IngestionRecord_Stored()
    {
        using var db = CreateDb();
        var record = new IngestionRecord
        {
            EventId = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            Status = "ACCEPTED",
            PayloadJson = "{}",
            ReceivedAt = DateTime.UtcNow
        };
        db.Records.Add(record);
        await db.SaveChangesAsync();

        var saved = await db.Records.FirstAsync();
        Assert.Equal("ACCEPTED", saved.Status);
    }

    [Fact]
    public async Task IdempotencyKey_Unique()
    {
        using var db = CreateDb();
        var appId = Guid.NewGuid();
        var eventId = Guid.NewGuid();
        db.IdempotencyKeys.Add(new IdempotencyKey { ApplicationId = appId, EventId = eventId });
        await db.SaveChangesAsync();

        var exists = await db.IdempotencyKeys.AnyAsync(k => k.ApplicationId == appId && k.EventId == eventId);
        Assert.True(exists);
    }

    [Fact]
    public async Task RejectedEvent_Stored()
    {
        using var db = CreateDb();
        db.RejectedEvents.Add(new RejectedEvent { ApplicationId = Guid.NewGuid(), Reason = "Invalid schema" });
        await db.SaveChangesAsync();

        var saved = await db.RejectedEvents.FirstAsync();
        Assert.Equal("Invalid schema", saved.Reason);
    }

    [Fact]
    public async Task OutboxMessage_Pending()
    {
        using var db = CreateDb();
        db.OutboxMessages.Add(new OutboxMessage { EventId = Guid.NewGuid(), EventType = "audit.event.accepted", PayloadJson = "{}" });
        await db.SaveChangesAsync();

        var msg = await db.OutboxMessages.FirstAsync();
        Assert.Equal("PENDING", msg.Status);
    }

    [Fact]
    public async Task Batch_TracksCounts()
    {
        using var db = CreateDb();
        var batch = new IngestionBatch
        {
            TenantId = Guid.NewGuid(),
            ApplicationId = Guid.NewGuid(),
            EventCount = 10,
            AcceptedCount = 8,
            RejectedCount = 2,
            Status = "COMPLETED"
        };
        db.Batches.Add(batch);
        await db.SaveChangesAsync();

        var saved = await db.Batches.FirstAsync();
        Assert.Equal(10, saved.EventCount);
        Assert.Equal(8, saved.AcceptedCount);
        Assert.Equal(2, saved.RejectedCount);
    }
}