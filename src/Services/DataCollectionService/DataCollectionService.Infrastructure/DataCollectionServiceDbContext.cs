using DataCollectionService.Domain;
using Microsoft.EntityFrameworkCore;

namespace DataCollectionService.Infrastructure;

public sealed class DataCollectionServiceDbContext(DbContextOptions<DataCollectionServiceDbContext> options) : DbContext(options)
{
    public DbSet<DataCollectionRecord> Records => Set<DataCollectionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DataCollectionRecord>();
        entity.ToTable("DataCollectionRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}