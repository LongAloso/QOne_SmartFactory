using AnalyticsService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AnalyticsService.Infrastructure;

public sealed class AnalyticsServiceDbContext(DbContextOptions<AnalyticsServiceDbContext> options) : DbContext(options)
{
    public DbSet<AnalyticsRecord> Records => Set<AnalyticsRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<AnalyticsRecord>();
        entity.ToTable("AnalyticsRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}