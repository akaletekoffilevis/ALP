using Alp.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Tenant.Infrastructure.Persistence;

public class TenantDbContext : DbContext
{
    public TenantDbContext(DbContextOptions<TenantDbContext> options) : base(options) { }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<ProjectEnvironment> Environments => Set<ProjectEnvironment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>(e =>
        {
            e.ToTable("organizations");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Slug).IsUnique();
            e.Property(x => x.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<Membership>(e =>
        {
            e.ToTable("memberships");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization).WithMany(o => o.Memberships).HasForeignKey(x => x.OrganizationId);
            e.Property(x => x.Role).HasMaxLength(50);
            e.Property(x => x.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<Project>(e =>
        {
            e.ToTable("projects");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization).WithMany(o => o.Projects).HasForeignKey(x => x.OrganizationId);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Slug).HasMaxLength(100).IsRequired();
            e.Property(x => x.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<Application>(e =>
        {
            e.ToTable("applications");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Project).WithMany(p => p.Applications).HasForeignKey(x => x.ProjectId);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Technology).HasMaxLength(100);
            e.Property(x => x.Status).HasMaxLength(30);
        });

        modelBuilder.Entity<ProjectEnvironment>(e =>
        {
            e.ToTable("environments");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Application).WithMany().HasForeignKey(x => x.ApplicationId);
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.Property(x => x.Status).HasMaxLength(30);
        });
    }
}