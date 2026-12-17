using Alp.Ingestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Ingestion.Infrastructure.Persistence;

public class IngestionDbContext : DbContext
{
    public IngestionDbContext(DbContextOptions<IngestionDbContext> options) : base(options) { }

    public DbSet<IngestionBatch> Batches => Set<IngestionBatch>();
    public DbSet<IngestionRecord> Records => Set<IngestionRecord>();
    public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();
    public DbSet<RejectedEvent> RejectedEvents => Set<RejectedEvent>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<IngestionBatch>(e =>
        {
            e.ToTable("ingestion_batches");
            e.HasKey(x => x.Id);
            e.Property(x => x.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<IngestionRecord>(e =>
        {
            e.ToTable("ingestion_records");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EventId);
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.PayloadJson).HasColumnType("jsonb");
            e.HasOne(x => x.Batch).WithMany().HasForeignKey(x => x.BatchId);
        });

        modelBuilder.Entity<IdempotencyKey>(e =>
        {
            e.ToTable("idempotency_keys");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ApplicationId, x.EventId }).IsUnique();
            e.Property(x => x.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<RejectedEvent>(e =>
        {
            e.ToTable("rejected_events");
            e.HasKey(x => x.Id);
            e.Property(x => x.Reason).HasMaxLength(500);
            e.Property(x => x.PayloadJson).HasColumnType("jsonb");
        });

        modelBuilder.Entity<OutboxMessage>(e =>
        {
            e.ToTable("outbox_messages");
            e.HasKey(x => x.Id);
            e.Property(x => x.EventType).HasMaxLength(100);
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.PayloadJson).HasColumnType("jsonb");
            e.HasIndex(x => x.Status);
        });
    }
}