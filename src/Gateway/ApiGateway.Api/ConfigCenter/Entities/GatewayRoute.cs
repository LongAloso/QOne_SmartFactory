using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Api.ConfigCenter.Entities;

public sealed class GatewayRoute
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(300)]
    public required string UpstreamPathTemplate { get; set; }

    [MaxLength(300)]
    public required string DownstreamPathTemplate { get; set; }

    [MaxLength(200)]
    public required string DownstreamHost { get; set; }

    public int DownstreamPort { get; set; }

    [MaxLength(10)]
    public string DownstreamScheme { get; set; } = "http";

    [MaxLength(200)]
    public string UpstreamHttpMethods { get; set; } = "GET";

    public int Priority { get; set; } = 1;
    public bool IsEnabled { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    [Timestamp]
    public byte[] RowVersion { get; set; } = [];

    public string[] GetMethods() => UpstreamHttpMethods
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(method => method.ToUpperInvariant())
        .Distinct(StringComparer.Ordinal)
        .ToArray();
}

