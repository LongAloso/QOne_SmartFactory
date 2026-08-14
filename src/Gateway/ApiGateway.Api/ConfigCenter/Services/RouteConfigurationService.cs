using System.Text.Json;
using ApiGateway.Api.ConfigCenter.Entities;
using ApiGateway.Api.ConfigCenter.Persistence;
using ApiGateway.Api.Configuration;
using ApiGateway.Api.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ApiGateway.Api.ConfigCenter.Services;

public sealed class RouteConfigurationService(
    GatewayDbContext dbContext,
    IWebHostEnvironment environment,
    IOptions<GatewayOptions> options,
    ILogger<RouteConfigurationService> logger)
{
    private static readonly SemaphoreSlim WriteLock = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        PropertyNamingPolicy = null
    };

    public async Task WriteRuntimeConfigurationAsync(CancellationToken cancellationToken = default)
    {
        await WriteLock.WaitAsync(cancellationToken);
        try
        {
            var routes = await dbContext.Routes
                .AsNoTracking()
                .Where(route => route.IsEnabled)
                .OrderByDescending(route => route.Priority)
                .ThenBy(route => route.Name)
                .ToListAsync(cancellationToken);

            var document = new { Routes = routes.Select(ToOcelotRoute) };
            var configuredPath = options.Value.RuntimeConfigPath;
            var fullPath = Path.IsPathRooted(configuredPath)
                ? configuredPath
                : Path.Combine(environment.ContentRootPath, configuredPath);
            var temporaryPath = fullPath + ".tmp";

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? environment.ContentRootPath);
            await File.WriteAllTextAsync(temporaryPath, JsonSerializer.Serialize(document, JsonOptions), cancellationToken);
            File.Move(temporaryPath, fullPath, overwrite: true);
            GatewayLog.RuntimeConfigurationWritten(logger, routes.Count, fullPath);
        }
        finally
        {
            WriteLock.Release();
        }
    }

    private static object ToOcelotRoute(GatewayRoute route) => new
    {
        route.DownstreamPathTemplate,
        route.UpstreamPathTemplate,
        UpstreamHttpMethod = route.GetMethods(),
        DownstreamScheme = route.DownstreamScheme,
        DownstreamHostAndPorts = new[] { new { Host = route.DownstreamHost, Port = route.DownstreamPort } },
        route.Priority
    };
}
