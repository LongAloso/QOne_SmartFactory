# QOne_SmartFactory repository context

- Architecture baseline: microservices with Clean Architecture per service.
- Target framework: .NET 8; package versions are centralized in `Directory.Packages.props`.
- Entry point: `ApiGateway`; internal service traffic is HTTP and asynchronous traffic uses RabbitMQ.
- Every service owns its SQL Server database. Never query another service database directly.
- Domain must not reference Application, Infrastructure or Api.
- Application contains use cases and ports; Infrastructure implements adapters.
- Shared code is limited to `BuildingBlocks` contracts, messaging and observability.
- Add a service with `eng/New-QOneService.ps1`, then regenerate `QOne_SmartFactory.sln`.
- Do not commit secrets, generated runtime gateway configuration, `bin` or `obj`.
- Development may use `EnsureCreated`; production must use reviewed EF migrations in CI/CD.
