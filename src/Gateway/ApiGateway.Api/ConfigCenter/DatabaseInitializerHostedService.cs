using ApiGateway.Api.ConfigCenter.Entities;
using ApiGateway.Api.ConfigCenter.Persistence;
using ApiGateway.Api.ConfigCenter.Services;
using ApiGateway.Api.Configuration;
using ApiGateway.Api.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ApiGateway.Api.ConfigCenter;

public sealed class DatabaseInitializerHostedService(
    IServiceProvider serviceProvider,
    IOptions<GatewayOptions> options,
    ILogger<DatabaseInitializerHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.ApplyDatabaseChangesOnStartup)
        {
            GatewayLog.DatabaseInitializationDisabled(logger);
            return;
        }

        await using var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GatewayDbContext>();
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        var existingRouteNames = await dbContext.Routes
            .Select(route => route.Name)
            .ToListAsync(cancellationToken);
        var existingNames = existingRouteNames.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missingRoutes = SeedRoutes().Where(route => !existingNames.Contains(route.Name)).ToArray();
        if (missingRoutes.Length > 0)
        {
            dbContext.Routes.AddRange(missingRoutes);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await scope.ServiceProvider.GetRequiredService<RouteConfigurationService>()
            .WriteRuntimeConfigurationAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static IEnumerable<GatewayRoute> SeedRoutes()
    {
        yield return Create("identity-service", "identity", "identity-service");
        yield return Create("config-service", "config", "config-service");
        yield return Create("quality-service", "quality", "quality-service");
        yield return Create("measurement-service", "measurement", "measurement-service");
        yield return Create("gage-service", "gage", "gage-service");
        yield return Create("analytics-service", "analytics", "analytics-service");
        yield return Create("workflow-service", "workflow", "workflow-service");
        yield return Create("notification-service", "notification", "notification-service");
        yield return Create("document-service", "document", "document-service");
        yield return Create("production-service", "production", "production-service");
        yield return Create("inventory-service", "inventory", "inventory-service");
        yield return Create("audit-logging-service", "audit-logging", "audit-logging-service");
        yield return Create("data-collection-service", "data-collection", "data-collection-service");
        yield return Create("mes-edge-service", "mes-edge", "mes-edge-service");
        yield return Create("mes-historian-service", "mes-historian", "mes-historian-service");
    }

    private static GatewayRoute Create(string name, string segment, string host) => new()
    {
        Name = name,
        UpstreamPathTemplate = $"/{segment}/{{everything}}",
        DownstreamPathTemplate = $"/api/{segment}/{{everything}}",
        DownstreamHost = host,
        DownstreamPort = 8080,
        UpstreamHttpMethods = "GET,POST,PUT,PATCH,DELETE"
    };
}
