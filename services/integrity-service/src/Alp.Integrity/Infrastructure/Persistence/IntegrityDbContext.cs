using Alp.Integrity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Integrity.Infrastructure.Persistence;

public class IntegrityDbContext : DbContext
{
    public IntegrityDbContext(DbContextOptions<IntegrityDbContext> options) : base(options) { }

    public DbSet<IntegrityRecord> Records => Set<IntegrityRecord>();
    public DbSet<IntegrityCheckpoint> Checkpoints => Set<IntegrityCheckpoint>();
    public DbSet<VerificationJob> VerificationJobs => Set<VerificationJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IntegrityRecord>(e =>
        {
            e.ToTable("integrity_records");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EventId);
            e.Property(x => x.HashAlgorithm).HasMaxLength(30);
            e.Property(x => x.EventHash).HasMaxLength(128).IsRequired();
        });

        modelBuilder.Entity<IntegrityCheckpoint>(e =>
        {
            e.ToTable("integrity_checkpoints");
            e.HasKey(x => x.Id);
            e.Property(x => x.MerkleRoot).HasMaxLength(128);
            e.Property(x => x.Signature).HasMaxLength(512);
            e.Property(x => x.SignatureAlgorithm).HasMaxLength(30);
            e.Property(x => x.KeyId).HasMaxLength(50);
        });

        modelBuilder.Entity<VerificationJob>(e =>
        {
            e.ToTable("verification_jobs");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EventId);
            e.Property(x => x.Status).HasMaxLength(30);
        });
    }
}