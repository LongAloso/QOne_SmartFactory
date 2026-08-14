# API Gateway project context

- Target framework: .NET 8.
- Gateway engine: Ocelot.
- Persistent configuration: EF Core with SQL Server.
- Keep gateway concerns inside `ApiGateway.Api`; do not add business-domain logic.
- Static fallback routes belong in `ocelot.json`.
- Runtime routes are managed through `ConfigCenter` and written to `ocelot.runtime.json`.
- Protect all configuration endpoints and never commit secrets.
- Preserve correlation IDs across downstream requests when extending routing behavior.
- Add or update tests for route mapping and configuration generation changes.
