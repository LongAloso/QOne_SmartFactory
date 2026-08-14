using Microsoft.Extensions.DependencyInjection;

namespace DocumentService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<DocumentRecordService>();
        return services;
    }
}