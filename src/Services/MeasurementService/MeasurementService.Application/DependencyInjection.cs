using Microsoft.Extensions.DependencyInjection;

namespace MeasurementService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<MeasurementRecordService>();
        return services;
    }
}