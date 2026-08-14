using DocumentService.Domain;
using Microsoft.EntityFrameworkCore;

namespace DocumentService.Infrastructure;

public sealed class DocumentServiceDbContext(DbContextOptions<DocumentServiceDbContext> options) : DbContext(options)
{
    public DbSet<DocumentRecord> Records => Set<DocumentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DocumentRecord>();
        entity.ToTable("DocumentRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}