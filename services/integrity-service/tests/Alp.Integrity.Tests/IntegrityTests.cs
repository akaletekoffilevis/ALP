using Alp.Integrity.Domain.Entities;
using Alp.Integrity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace Alp.Integrity.Tests;

public class IntegrityTests
{
    private IntegrityDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<IntegrityDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new IntegrityDbContext(options);
    }

    [Fact]
    public async Task IntegrityRecord_Stored()
    {
        using var db = CreateDb();
        var record = new IntegrityRecord
        {
            EventId = Guid.NewGuid(),
            ProjectId = Guid.NewGuid(),
            HashAlgorithm = "SHA-256",
            EventHash = "abc123",
            CreatedAt = DateTime.UtcNow
        };
        db.Records.Add(record);
        await db.SaveChangesAsync();

        var saved = await db.Records.FirstAsync();
        Assert.Equal("SHA-256", saved.HashAlgorithm);
        Assert.Equal("abc123", saved.EventHash);
    }

    [Fact]
    public void Sha256_ProducesConsistentHash()
    {
        var input = "test payload";
        var hash1 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
        var hash2 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input))).ToLowerInvariant();
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void Sha256_DifferentInputs_DifferentHashes()
    {
        var hash1 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("input1"))).ToLowerInvariant();
        var hash2 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("input2"))).ToLowerInvariant();
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public async Task Checkpoint_Stored()
    {
        using var db = CreateDb();
        var checkpoint = new IntegrityCheckpoint
        {
            ProjectId = Guid.NewGuid(),
            MerkleRoot = "merkleroot123",
            Signature = "sig456",
            SignatureAlgorithm = "HMAC-SHA256",
            KeyId = "dev-key",
            CreatedAt = DateTime.UtcNow
        };
        db.Checkpoints.Add(checkpoint);
        await db.SaveChangesAsync();

        var saved = await db.Checkpoints.FirstAsync();
        Assert.Equal("merkleroot123", saved.MerkleRoot);
        Assert.Equal("HMAC-SHA256", saved.SignatureAlgorithm);
    }

    [Fact]
    public async Task VerificationJob_Stored()
    {
        using var db = CreateDb();
        var job = new VerificationJob
        {
            EventId = Guid.NewGuid(),
            Status = "VALID",
            Result = "OK",
            CreatedAt = DateTime.UtcNow
        };
        db.VerificationJobs.Add(job);
        await db.SaveChangesAsync();

        var saved = await db.VerificationJobs.FirstAsync();
        Assert.Equal("VALID", saved.Status);
    }
}