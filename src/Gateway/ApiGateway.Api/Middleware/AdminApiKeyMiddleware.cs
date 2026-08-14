using System.Security.Cryptography;
using System.Text;
using ApiGateway.Api.Configuration;
using Microsoft.Extensions.Options;

namespace ApiGateway.Api.Middleware;

public sealed class AdminApiKeyMiddleware(RequestDelegate next, IOptions<GatewayOptions> options)
{
    private const string HeaderName = "X-Gateway-Admin-Key";

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api/config"))
        {
            await next(context);
            return;
        }

        var configuredKey = options.Value.AdminApiKey;
        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsJsonAsync(new { error = "Gateway admin API is not configured." });
            return;
        }

        var suppliedKey = context.Request.Headers[HeaderName].ToString();
        if (!FixedTimeEquals(configuredKey, suppliedKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid gateway admin key." });
            return;
        }

        await next(context);
    }

    private static bool FixedTimeEquals(string expected, string actual)
    {
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        var actualBytes = Encoding.UTF8.GetBytes(actual);
        return expectedBytes.Length == actualBytes.Length
            && CryptographicOperations.FixedTimeEquals(expectedBytes, actualBytes);
    }
}

