using Microsoft.Extensions.DependencyInjection;

namespace GageService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GageRecordService>();
        return services;
    }
}