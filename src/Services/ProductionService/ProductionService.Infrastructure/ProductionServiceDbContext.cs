using ProductionService.Domain;
using Microsoft.EntityFrameworkCore;

namespace ProductionService.Infrastructure;

public sealed class ProductionServiceDbContext(DbContextOptions<ProductionServiceDbContext> options) : DbContext(options)
{
    public DbSet<ProductionRecord> Records => Set<ProductionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ProductionRecord>();
        entity.ToTable("ProductionRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}