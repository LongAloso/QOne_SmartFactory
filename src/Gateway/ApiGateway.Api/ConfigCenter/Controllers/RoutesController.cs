using ApiGateway.Api.ConfigCenter.Contracts;
using ApiGateway.Api.ConfigCenter.Entities;
using ApiGateway.Api.ConfigCenter.Persistence;
using ApiGateway.Api.ConfigCenter.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiGateway.Api.ConfigCenter.Controllers;

[ApiController]
[Route("api/config/routes")]
public sealed class RoutesController(GatewayDbContext dbContext, RouteConfigurationService configurationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GatewayRoute>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await dbContext.Routes.AsNoTracking().OrderBy(route => route.Name).ToListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GatewayRoute>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var route = await dbContext.Routes.AsNoTracking().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return route is null ? NotFound() : Ok(route);
    }

    [HttpPost]
    public async Task<ActionResult<GatewayRoute>> Create(UpsertGatewayRouteRequest request, CancellationToken cancellationToken)
    {
        if (await dbContext.Routes.AnyAsync(item => item.Name == request.Name, cancellationToken))
        {
            return Conflict(new { error = $"Route '{request.Name}' already exists." });
        }

        var route = Map(request);
        dbContext.Routes.Add(route);
        await dbContext.SaveChangesAsync(cancellationToken);
        await configurationService.WriteRuntimeConfigurationAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = route.Id }, route);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GatewayRoute>> Update(Guid id, UpsertGatewayRouteRequest request, CancellationToken cancellationToken)
    {
        var route = await dbContext.Routes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (route is null)
        {
            return NotFound();
        }

        if (await dbContext.Routes.AnyAsync(item => item.Id != id && item.Name == request.Name, cancellationToken))
        {
            return Conflict(new { error = $"Route '{request.Name}' already exists." });
        }

        Apply(route, request);
        await dbContext.SaveChangesAsync(cancellationToken);
        await configurationService.WriteRuntimeConfigurationAsync(cancellationToken);
        return Ok(route);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var route = await dbContext.Routes.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (route is null)
        {
            return NotFound();
        }

        dbContext.Routes.Remove(route);
        await dbContext.SaveChangesAsync(cancellationToken);
        await configurationService.WriteRuntimeConfigurationAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("reload")]
    public async Task<IActionResult> Reload(CancellationToken cancellationToken)
    {
        await configurationService.WriteRuntimeConfigurationAsync(cancellationToken);
        return Accepted(new { message = "Runtime Ocelot configuration was regenerated." });
    }

    private static GatewayRoute Map(UpsertGatewayRouteRequest request)
    {
        var route = new GatewayRoute { Name = request.Name, UpstreamPathTemplate = request.UpstreamPathTemplate, DownstreamPathTemplate = request.DownstreamPathTemplate, DownstreamHost = request.DownstreamHost, DownstreamPort = request.DownstreamPort };
        Apply(route, request);
        return route;
    }

    private static void Apply(GatewayRoute route, UpsertGatewayRouteRequest request)
    {
        route.Name = request.Name.Trim();
        route.UpstreamPathTemplate = request.UpstreamPathTemplate.Trim();
        route.DownstreamPathTemplate = request.DownstreamPathTemplate.Trim();
        route.DownstreamHost = request.DownstreamHost.Trim();
        route.DownstreamPort = request.DownstreamPort;
        route.DownstreamScheme = request.DownstreamScheme.ToLowerInvariant();
        route.UpstreamHttpMethods = request.UpstreamHttpMethods;
        route.Priority = request.Priority;
        route.IsEnabled = request.IsEnabled;
        route.UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
