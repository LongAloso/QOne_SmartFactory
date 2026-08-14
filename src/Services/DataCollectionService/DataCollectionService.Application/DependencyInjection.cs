using Microsoft.Extensions.DependencyInjection;

namespace DataCollectionService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<DataCollectionRecordService>();
        return services;
    }
}