using MesHistorianService.Domain;
using Microsoft.EntityFrameworkCore;

namespace MesHistorianService.Infrastructure;

public sealed class MesHistorianServiceDbContext(DbContextOptions<MesHistorianServiceDbContext> options) : DbContext(options)
{
    public DbSet<MesHistorianRecord> Records => Set<MesHistorianRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<MesHistorianRecord>();
        entity.ToTable("MesHistorianRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}