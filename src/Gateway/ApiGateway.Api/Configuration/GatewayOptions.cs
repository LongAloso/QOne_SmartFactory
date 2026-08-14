namespace ApiGateway.Api.Configuration;

public sealed class GatewayOptions
{
    public const string SectionName = "Gateway";

    public string? AdminApiKey { get; init; }
    public string RuntimeConfigPath { get; init; } = "ocelot.runtime.json";
    public bool ApplyDatabaseChangesOnStartup { get; init; } = true;
}

