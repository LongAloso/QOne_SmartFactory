using Microsoft.Extensions.DependencyInjection;

namespace MesHistorianService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<MesHistorianRecordService>();
        return services;
    }
}