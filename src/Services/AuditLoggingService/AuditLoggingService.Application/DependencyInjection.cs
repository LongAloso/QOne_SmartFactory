using Microsoft.Extensions.DependencyInjection;

namespace AuditLoggingService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuditLoggingRecordService>();
        return services;
    }
}