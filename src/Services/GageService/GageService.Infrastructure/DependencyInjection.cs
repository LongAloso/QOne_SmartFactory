using System.Reflection;
using GageService.Application;
using BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GageService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ServiceDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ServiceDb is required.");
        services.AddDbContext<GageServiceDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5)));
        services.AddHealthChecks().AddDbContextCheck<GageServiceDbContext>("sql-server");
        services.AddScoped<IGageRecordRepository, GageRecordRepository>();
        services.AddRabbitMqMessaging(configuration, Assembly.GetExecutingAssembly());
        return services;
    }
}