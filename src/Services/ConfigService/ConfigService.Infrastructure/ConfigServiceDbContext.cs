using ConfigService.Domain;
using Microsoft.EntityFrameworkCore;

namespace ConfigService.Infrastructure;

public sealed class ConfigServiceDbContext(DbContextOptions<ConfigServiceDbContext> options) : DbContext(options)
{
    public DbSet<ConfigRecord> Records => Set<ConfigRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<ConfigRecord>();
        entity.ToTable("ConfigRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}