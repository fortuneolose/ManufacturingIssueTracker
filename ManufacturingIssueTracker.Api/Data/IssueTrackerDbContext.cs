using ManufacturingIssueTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ManufacturingIssueTracker.Api.Data;

public class IssueTrackerDbContext(DbContextOptions<IssueTrackerDbContext> options) : DbContext(options)
{
    public DbSet<ManufacturingIssue> Issues => Set<ManufacturingIssue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ManufacturingIssue>(entity =>
        {
            entity.Property(issue => issue.Title).HasMaxLength(120).IsRequired();
            entity.Property(issue => issue.Description).HasMaxLength(2_000).IsRequired();
            entity.Property(issue => issue.ProductionArea).HasMaxLength(80).IsRequired();
            entity.Property(issue => issue.Priority).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(issue => issue.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(issue => issue.RootCause).HasMaxLength(1_000);
            entity.Property(issue => issue.ResolutionNotes).HasMaxLength(1_000);
        });
    }
}
