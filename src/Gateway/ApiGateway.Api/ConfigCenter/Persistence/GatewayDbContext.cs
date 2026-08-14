using ApiGateway.Api.ConfigCenter.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiGateway.Api.ConfigCenter.Persistence;

public sealed class GatewayDbContext(DbContextOptions<GatewayDbContext> options) : DbContext(options)
{
    public DbSet<GatewayRoute> Routes => Set<GatewayRoute>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var route = modelBuilder.Entity<GatewayRoute>();
        route.ToTable("GatewayRoutes");
        route.HasKey(item => item.Id);
        route.HasIndex(item => item.Name).IsUnique();
        route.Property(item => item.RowVersion).IsRowVersion();
    }
}

