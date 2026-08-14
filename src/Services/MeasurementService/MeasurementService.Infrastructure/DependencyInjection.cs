using System.Reflection;
using MeasurementService.Application;
using BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeasurementService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ServiceDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ServiceDb is required.");
        services.AddDbContext<MeasurementServiceDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5)));
        services.AddHealthChecks().AddDbContextCheck<MeasurementServiceDbContext>("sql-server");
        services.AddScoped<IMeasurementRecordRepository, MeasurementRecordRepository>();
        services.AddRabbitMqMessaging(configuration, Assembly.GetExecutingAssembly());
        return services;
    }
}