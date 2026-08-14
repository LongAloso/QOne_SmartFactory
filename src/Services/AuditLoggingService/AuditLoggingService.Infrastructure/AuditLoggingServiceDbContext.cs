using AuditLoggingService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AuditLoggingService.Infrastructure;

public sealed class AuditLoggingServiceDbContext(DbContextOptions<AuditLoggingServiceDbContext> options) : DbContext(options)
{
    public DbSet<AuditLoggingRecord> Records => Set<AuditLoggingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<AuditLoggingRecord>();
        entity.ToTable("AuditLoggingRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}