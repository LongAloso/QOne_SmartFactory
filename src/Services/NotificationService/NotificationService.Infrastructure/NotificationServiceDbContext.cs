using NotificationService.Domain;
using Microsoft.EntityFrameworkCore;

namespace NotificationService.Infrastructure;

public sealed class NotificationServiceDbContext(DbContextOptions<NotificationServiceDbContext> options) : DbContext(options)
{
    public DbSet<NotificationRecord> Records => Set<NotificationRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<NotificationRecord>();
        entity.ToTable("NotificationRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}