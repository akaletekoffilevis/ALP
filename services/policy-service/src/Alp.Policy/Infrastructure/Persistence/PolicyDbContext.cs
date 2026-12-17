using Alp.Policy.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Policy.Infrastructure.Persistence;

public class PolicyDbContext : DbContext
{
    public PolicyDbContext(DbContextOptions<PolicyDbContext> options) : base(options) { }

    public DbSet<AuditPolicy> Policies => Set<AuditPolicy>();
    public DbSet<PolicyVersion> Versions => Set<PolicyVersion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<AuditPolicy>(e =>
        {
            e.ToTable("audit_policies");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Status).HasMaxLength(30);
        });
        modelBuilder.Entity<PolicyVersion>(e =>
        {
            e.ToTable("policy_versions");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Policy).WithMany().HasForeignKey(x => x.PolicyId);
            e.Property(x => x.ConfigurationJson).HasColumnType("jsonb");
        });
    }
}