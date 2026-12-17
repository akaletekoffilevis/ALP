using Alp.Query.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Query.Infrastructure.Persistence;

public class QueryDbContext : DbContext
{
    public QueryDbContext(DbContextOptions<QueryDbContext> options) : base(options) { }

    public DbSet<AuditEventProjection> Projections => Set<AuditEventProjection>();
    public DbSet<ProjectionOffset> Offsets => Set<ProjectionOffset>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AuditEventProjection>(e =>
        {
            e.ToTable("audit_event_projection");
            e.HasKey(x => x.Id);
            e.Property(x => x.Action).HasMaxLength(150);
            e.Property(x => x.Outcome).HasMaxLength(30);
            e.Property(x => x.Environment).HasMaxLength(30);
            e.Property(x => x.PayloadJson).HasColumnType("jsonb");
            e.HasIndex(x => new { x.ProjectId, x.OccurredAt });
            e.HasIndex(x => x.ActorId);
            e.HasIndex(x => new { x.ResourceType, x.ResourceId });
            e.HasIndex(x => x.CorrelationId);
            e.HasIndex(x => x.Action);
        });

        modelBuilder.Entity<ProjectionOffset>(e =>
        {
            e.ToTable("projection_offsets");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.ConsumerName).IsUnique();
        });
    }
}