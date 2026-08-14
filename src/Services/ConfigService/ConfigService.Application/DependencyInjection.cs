using Microsoft.Extensions.DependencyInjection;

namespace ConfigService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ConfigRecordService>();
        return services;
    }
}