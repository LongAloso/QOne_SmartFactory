using Microsoft.Extensions.DependencyInjection;

namespace ProductionService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ProductionRecordService>();
        return services;
    }
}