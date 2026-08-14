using MesEdgeService.Domain;
using Microsoft.EntityFrameworkCore;

namespace MesEdgeService.Infrastructure;

public sealed class MesEdgeServiceDbContext(DbContextOptions<MesEdgeServiceDbContext> options) : DbContext(options)
{
    public DbSet<MesEdgeRecord> Records => Set<MesEdgeRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<MesEdgeRecord>();
        entity.ToTable("MesEdgeRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}