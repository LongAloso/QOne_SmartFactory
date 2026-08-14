using ApiGateway.Api.ConfigCenter.Entities;
using Xunit;

namespace ApiGateway.Tests;

public sealed class GatewayRouteTests
{
    [Fact]
    public void GetMethodsNormalizesAndRemovesDuplicates()
    {
        var route = new GatewayRoute
        {
            Name = "identity",
            UpstreamPathTemplate = "/identity/{everything}",
            DownstreamPathTemplate = "/api/{everything}",
            DownstreamHost = "identity-service",
            DownstreamPort = 8080,
            UpstreamHttpMethods = "get, POST, get"
        };

        Assert.Equal(["GET", "POST"], route.GetMethods());
    }
}
