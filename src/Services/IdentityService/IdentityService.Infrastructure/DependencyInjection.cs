using System.Reflection;
using IdentityService.Application;
using BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ServiceDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ServiceDb is required.");
        services.AddDbContext<IdentityServiceDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5)));
        services.AddHealthChecks().AddDbContextCheck<IdentityServiceDbContext>("sql-server");
        services.AddScoped<IIdentityRecordRepository, IdentityRecordRepository>();
        services.AddRabbitMqMessaging(configuration, Assembly.GetExecutingAssembly());
        return services;
    }
}