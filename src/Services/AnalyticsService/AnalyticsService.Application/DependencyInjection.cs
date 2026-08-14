using Microsoft.Extensions.DependencyInjection;

namespace AnalyticsService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AnalyticsRecordService>();
        return services;
    }
}