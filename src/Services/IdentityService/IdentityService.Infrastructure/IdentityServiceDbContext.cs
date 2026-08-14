using IdentityService.Domain;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure;

public sealed class IdentityServiceDbContext(DbContextOptions<IdentityServiceDbContext> options) : DbContext(options)
{
    public DbSet<IdentityRecord> Records => Set<IdentityRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<IdentityRecord>();
        entity.ToTable("IdentityRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}