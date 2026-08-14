using System.Reflection;
using QualityService.Application;
using BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace QualityService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ServiceDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ServiceDb is required.");
        services.AddDbContext<QualityServiceDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5)));
        services.AddHealthChecks().AddDbContextCheck<QualityServiceDbContext>("sql-server");
        services.AddScoped<IQualityRecordRepository, QualityRecordRepository>();
        services.AddRabbitMqMessaging(configuration, Assembly.GetExecutingAssembly());
        return services;
    }
}