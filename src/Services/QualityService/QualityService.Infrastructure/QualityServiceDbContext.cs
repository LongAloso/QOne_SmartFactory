using QualityService.Domain;
using Microsoft.EntityFrameworkCore;

namespace QualityService.Infrastructure;

public sealed class QualityServiceDbContext(DbContextOptions<QualityServiceDbContext> options) : DbContext(options)
{
    public DbSet<QualityRecord> Records => Set<QualityRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<QualityRecord>();
        entity.ToTable("QualityRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}