using Microsoft.Extensions.DependencyInjection;

namespace MesEdgeService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<MesEdgeRecordService>();
        return services;
    }
}