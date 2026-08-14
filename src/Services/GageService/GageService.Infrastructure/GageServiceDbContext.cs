using GageService.Domain;
using Microsoft.EntityFrameworkCore;

namespace GageService.Infrastructure;

public sealed class GageServiceDbContext(DbContextOptions<GageServiceDbContext> options) : DbContext(options)
{
    public DbSet<GageRecord> Records => Set<GageRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<GageRecord>();
        entity.ToTable("GageRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}