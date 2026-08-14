using MeasurementService.Domain;
using Microsoft.EntityFrameworkCore;

namespace MeasurementService.Infrastructure;

public sealed class MeasurementServiceDbContext(DbContextOptions<MeasurementServiceDbContext> options) : DbContext(options)
{
    public DbSet<MeasurementRecord> Records => Set<MeasurementRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<MeasurementRecord>();
        entity.ToTable("MeasurementRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}