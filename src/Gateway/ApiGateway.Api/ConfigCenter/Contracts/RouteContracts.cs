using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Api.ConfigCenter.Contracts;

public sealed record UpsertGatewayRouteRequest(
    [property: Required, MaxLength(100)] string Name,
    [property: Required, MaxLength(300)] string UpstreamPathTemplate,
    [property: Required, MaxLength(300)] string DownstreamPathTemplate,
    [property: Required, MaxLength(200)] string DownstreamHost,
    [property: Range(1, 65535)] int DownstreamPort,
    [property: Required, RegularExpression("https?")] string DownstreamScheme,
    [property: Required, MaxLength(200)] string UpstreamHttpMethods,
    int Priority = 1,
    bool IsEnabled = true);

