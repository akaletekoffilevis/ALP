using Alp.Reporting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Reporting.Infrastructure.Persistence;

public class ReportingDbContext : DbContext
{
    public ReportingDbContext(DbContextOptions<ReportingDbContext> options) : base(options) { }

    public DbSet<ReportRequest> Reports => Set<ReportRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ReportRequest>(e =>
        {
            e.ToTable("report_requests");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.Property(x => x.Format).HasMaxLength(10);
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.FiltersJson).HasColumnType("jsonb");
            e.Property(x => x.FilePath).HasMaxLength(500);
        });
    }
}