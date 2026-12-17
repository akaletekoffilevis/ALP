using Alp.Storage.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Storage.Infrastructure.Persistence;

public class StorageDbContext : DbContext
{
    public StorageDbContext(DbContextOptions<StorageDbContext> options) : base(options) { }

    public DbSet<AuditEvent> Events => Set<AuditEvent>();
    public DbSet<AuditChange> Changes => Set<AuditChange>();
    public DbSet<StorageOutbox> Outbox => Set<StorageOutbox>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AuditEvent>(e =>
        {
            e.ToTable("audit_events");
            e.HasKey(x => x.Id);
            e.Property(x => x.Action).HasMaxLength(150).IsRequired();
            e.Property(x => x.Outcome).HasMaxLength(30);
            e.Property(x => x.Environment).HasMaxLength(30);
            e.Property(x => x.SchemaVersion).HasMaxLength(30);
            e.Property(x => x.PayloadJson).HasColumnType("jsonb");
            e.Property(x => x.IntegrityStatus).HasMaxLength(30);
            e.HasIndex(x => new { x.ProjectId, x.OccurredAt });
            e.HasIndex(x => x.ActorId);
            e.HasIndex(x => new { x.ResourceType, x.ResourceId });
            e.HasIndex(x => x.CorrelationId);
        });

        modelBuilder.Entity<AuditChange>(e =>
        {
            e.ToTable("audit_changes");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Event).WithMany().HasForeignKey(x => x.EventId);
            e.Property(x => x.FieldName).HasMaxLength(150);
        });

        modelBuilder.Entity<StorageOutbox>(e =>
        {
            e.ToTable("storage_outbox");
            e.HasKey(x => x.Id);
            e.Property(x => x.EventType).HasMaxLength(100);
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.PayloadJson).HasColumnType("jsonb");
            e.HasIndex(x => x.Status);
        });
    }
}