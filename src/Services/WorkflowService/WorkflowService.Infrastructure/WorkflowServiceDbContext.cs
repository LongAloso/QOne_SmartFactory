using WorkflowService.Domain;
using Microsoft.EntityFrameworkCore;

namespace WorkflowService.Infrastructure;

public sealed class WorkflowServiceDbContext(DbContextOptions<WorkflowServiceDbContext> options) : DbContext(options)
{
    public DbSet<WorkflowRecord> Records => Set<WorkflowRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<WorkflowRecord>();
        entity.ToTable("WorkflowRecords");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}