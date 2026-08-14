using System.Reflection;
using ProductionService.Application;
using BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ProductionService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ServiceDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ServiceDb is required.");
        services.AddDbContext<ProductionServiceDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5)));
        services.AddHealthChecks().AddDbContextCheck<ProductionServiceDbContext>("sql-server");
        services.AddScoped<IProductionRecordRepository, ProductionRecordRepository>();
        services.AddRabbitMqMessaging(configuration, Assembly.GetExecutingAssembly());
        return services;
    }
}