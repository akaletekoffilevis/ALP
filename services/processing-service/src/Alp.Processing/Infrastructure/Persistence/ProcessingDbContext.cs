using Alp.Processing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alp.Processing.Infrastructure.Persistence;

public class ProcessingDbContext : DbContext
{
    public ProcessingDbContext(DbContextOptions<ProcessingDbContext> options) : base(options) { }

    public DbSet<ProcessingJob> Jobs => Set<ProcessingJob>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ProcessingJob>(e =>
        {
            e.ToTable("processing_jobs");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.EventId);
            e.Property(x => x.Status).HasMaxLength(30);
        });
        modelBuilder.Entity<ProcessedMessage>(e =>
        {
            e.ToTable("processed_messages");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ConsumerName, x.MessageId }).IsUnique();
        });
    }
}