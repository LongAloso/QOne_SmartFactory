param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[A-Z][A-Za-z0-9]+Service$')]
    [string]$Name,

    [Parameter(Mandatory = $true)]
    [ValidateRange(5001, 5999)]
    [int]$Port,

    [string]$DatabaseName = "QOne$Name"
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$servicesRoot = Join-Path $repoRoot 'src\Services'
$serviceRoot = Join-Path $servicesRoot $Name

if (Test-Path -LiteralPath $serviceRoot) {
    throw "Service already exists: $serviceRoot"
}

$layers = @('Api', 'Application', 'Domain', 'Infrastructure', 'Tests')
foreach ($layer in $layers) {
    New-Item -ItemType Directory -Force -Path (Join-Path $serviceRoot "$Name.$layer") | Out-Null
}

$entityName = $Name -replace 'Service$', 'Record'
$routeSegment = (($Name -replace 'Service$', '') -creplace '([a-z0-9])([A-Z])', '$1-$2').ToLowerInvariant()
$apiProject = "$Name.Api"
$applicationProject = "$Name.Application"
$domainProject = "$Name.Domain"
$infrastructureProject = "$Name.Infrastructure"
$testsProject = "$Name.Tests"

function Write-Utf8File([string]$Path, [string]$Content) {
    $directory = Split-Path -Parent $Path
    if ($directory) { New-Item -ItemType Directory -Force -Path $directory | Out-Null }
    [System.IO.File]::WriteAllText($Path, $Content, [System.Text.UTF8Encoding]::new($false))
}

Write-Utf8File (Join-Path $serviceRoot "$domainProject/$domainProject.csproj") @"
<Project Sdk="Microsoft.NET.Sdk" />
"@

Write-Utf8File (Join-Path $serviceRoot "$domainProject/$entityName.cs") @"
namespace $domainProject;

public sealed class $entityName
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Code { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
"@

Write-Utf8File (Join-Path $serviceRoot "$applicationProject/$applicationProject.csproj") @"
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.DependencyInjection.Abstractions" />
    <ProjectReference Include="..\$domainProject\$domainProject.csproj" />
    <ProjectReference Include="..\..\..\BuildingBlocks\BuildingBlocks.Contracts\BuildingBlocks.Contracts.csproj" />
  </ItemGroup>
</Project>
"@

Write-Utf8File (Join-Path $serviceRoot "$applicationProject/I${entityName}Repository.cs") @"
using $domainProject;

namespace $applicationProject;

public interface I${entityName}Repository
{
    Task<IReadOnlyList<$entityName>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync($entityName entity, CancellationToken cancellationToken = default);
}
"@

Write-Utf8File (Join-Path $serviceRoot "$applicationProject/${entityName}Service.cs") @"
using $domainProject;

namespace $applicationProject;

public sealed class ${entityName}Service(I${entityName}Repository repository)
{
    public Task<IReadOnlyList<$entityName>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public async Task<$entityName> CreateAsync(string code, string? description, CancellationToken cancellationToken = default)
    {
        var entity = new $entityName { Code = code.Trim(), Description = description?.Trim() };
        await repository.AddAsync(entity, cancellationToken);
        return entity;
    }
}
"@

Write-Utf8File (Join-Path $serviceRoot "$applicationProject/DependencyInjection.cs") @"
using Microsoft.Extensions.DependencyInjection;

namespace $applicationProject;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<${entityName}Service>();
        return services;
    }
}
"@

Write-Utf8File (Join-Path $serviceRoot "$infrastructureProject/$infrastructureProject.csproj") @"
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" />
    <PackageReference Include="Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\$applicationProject\$applicationProject.csproj" />
    <ProjectReference Include="..\$domainProject\$domainProject.csproj" />
    <ProjectReference Include="..\..\..\BuildingBlocks\BuildingBlocks.Messaging\BuildingBlocks.Messaging.csproj" />
  </ItemGroup>
</Project>
"@

Write-Utf8File (Join-Path $serviceRoot "$infrastructureProject/${Name}DbContext.cs") @"
using $domainProject;
using Microsoft.EntityFrameworkCore;

namespace $infrastructureProject;

public sealed class ${Name}DbContext(DbContextOptions<${Name}DbContext> options) : DbContext(options)
{
    public DbSet<$entityName> Records => Set<$entityName>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<$entityName>();
        entity.ToTable("${entityName}s");
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code).IsUnique();
        entity.Property(item => item.Code).HasMaxLength(100);
        entity.Property(item => item.Description).HasMaxLength(500);
    }
}
"@

Write-Utf8File (Join-Path $serviceRoot "$infrastructureProject/${entityName}Repository.cs") @"
using $applicationProject;
using $domainProject;
using Microsoft.EntityFrameworkCore;

namespace $infrastructureProject;

internal sealed class ${entityName}Repository(${Name}DbContext dbContext) : I${entityName}Repository
{
    public async Task<IReadOnlyList<$entityName>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Records.AsNoTracking().OrderBy(item => item.Code).ToListAsync(cancellationToken);

    public async Task AddAsync($entityName entity, CancellationToken cancellationToken = default)
    {
        dbContext.Records.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
"@

Write-Utf8File (Join-Path $serviceRoot "$infrastructureProject/DependencyInjection.cs") @"
using System.Reflection;
using $applicationProject;
using BuildingBlocks.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace $infrastructureProject;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ServiceDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ServiceDb is required.");
        services.AddDbContext<${Name}DbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5)));
        services.AddHealthChecks().AddDbContextCheck<${Name}DbContext>("sql-server");
        services.AddScoped<I${entityName}Repository, ${entityName}Repository>();
        services.AddRabbitMqMessaging(configuration, Assembly.GetExecutingAssembly());
        return services;
    }
}
"@

Write-Utf8File (Join-Path $serviceRoot "$apiProject/$apiProject.csproj") @"
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <RootNamespace>$apiProject</RootNamespace>
    <UserSecretsId>qone-$routeSegment-dev</UserSecretsId>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Swashbuckle.AspNetCore" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\$applicationProject\$applicationProject.csproj" />
    <ProjectReference Include="..\$infrastructureProject\$infrastructureProject.csproj" />
    <ProjectReference Include="..\..\..\BuildingBlocks\BuildingBlocks.Observability\BuildingBlocks.Observability.csproj" />
  </ItemGroup>
</Project>
"@

Write-Utf8File (Join-Path $serviceRoot "$apiProject/Program.cs") @"
using $applicationProject;
using $infrastructureProject;
using $apiProject.Contracts;
using BuildingBlocks.Observability;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddServiceDefaults();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapServiceDefaults();
app.MapGet("/", () => Results.Ok(new { service = "$Name", status = "ready" }));
app.MapGet("/api/$routeSegment/records", async (${entityName}Service service, CancellationToken cancellationToken) =>
    Results.Ok(await service.GetAllAsync(cancellationToken)));
app.MapPost("/api/$routeSegment/records", async (CreateRecordRequest request, ${entityName}Service service, CancellationToken cancellationToken) =>
    Results.Created("/api/$routeSegment/records", await service.CreateAsync(request.Code, request.Description, cancellationToken)));

if (app.Configuration.GetValue("Database:ApplyChangesOnStartup", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<${Name}DbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await app.RunAsync();

public partial class Program;
"@

Write-Utf8File (Join-Path $serviceRoot "$apiProject/Contracts/CreateRecordRequest.cs") @"
namespace $apiProject.Contracts;

public sealed record CreateRecordRequest(string Code, string? Description);
"@

Write-Utf8File (Join-Path $serviceRoot "$apiProject/appsettings.json") @"
{
  "ConnectionStrings": {
    "ServiceDb": "Server=(localdb)\\MSSQLLocalDB;Database=$DatabaseName;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "RabbitMq": {
    "Host": "localhost",
    "VirtualHost": "/",
    "Username": "guest",
    "Password": "guest"
  },
  "Database": {
    "ApplyChangesOnStartup": true
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
"@

Write-Utf8File (Join-Path $serviceRoot "$apiProject/Properties/launchSettings.json") @"
{
  "`$schema": "http://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "http://localhost:$Port",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
"@

Write-Utf8File (Join-Path $serviceRoot "$apiProject/Dockerfile") @"
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/BuildingBlocks/BuildingBlocks.Contracts/BuildingBlocks.Contracts.csproj", "src/BuildingBlocks/BuildingBlocks.Contracts/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Messaging/BuildingBlocks.Messaging.csproj", "src/BuildingBlocks/BuildingBlocks.Messaging/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Observability/BuildingBlocks.Observability.csproj", "src/BuildingBlocks/BuildingBlocks.Observability/"]
COPY ["src/Services/$Name/$domainProject/$domainProject.csproj", "src/Services/$Name/$domainProject/"]
COPY ["src/Services/$Name/$applicationProject/$applicationProject.csproj", "src/Services/$Name/$applicationProject/"]
COPY ["src/Services/$Name/$infrastructureProject/$infrastructureProject.csproj", "src/Services/$Name/$infrastructureProject/"]
COPY ["src/Services/$Name/$apiProject/$apiProject.csproj", "src/Services/$Name/$apiProject/"]
RUN dotnet restore "src/Services/$Name/$apiProject/$apiProject.csproj"
COPY . .
WORKDIR "/src/src/Services/$Name/$apiProject"
RUN dotnet publish "$apiProject.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "$apiProject.dll"]
"@

Write-Utf8File (Join-Path $serviceRoot 'docker-compose.dev.yml') @"
services:
  $routeSegment-service:
    build:
      context: ../../..
      dockerfile: src/Services/$Name/$apiProject/Dockerfile
    ports: ["$Port`:8080"]
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ASPNETCORE_URLS: http://+:8080
      ConnectionStrings__ServiceDb: Server=sqlserver,1433;Database=$DatabaseName;User Id=sa;Password=`${SQL_SA_PASSWORD};TrustServerCertificate=True
      RabbitMq__Host: rabbitmq
      RabbitMq__Username: `${RABBITMQ_USER}
      RabbitMq__Password: `${RABBITMQ_PASSWORD}
    depends_on:
      sqlserver: { condition: service_healthy }
      rabbitmq: { condition: service_healthy }
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_PID: Developer
      MSSQL_SA_PASSWORD: `${SQL_SA_PASSWORD}
    ports: ["1433:1433"]
    healthcheck:
      test: ["CMD-SHELL", "/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P \"`$`${MSSQL_SA_PASSWORD}\" -C -Q 'SELECT 1' || exit 1"]
      interval: 10s
      timeout: 5s
      retries: 12
  rabbitmq:
    image: rabbitmq:4-management
    environment:
      RABBITMQ_DEFAULT_USER: `${RABBITMQ_USER}
      RABBITMQ_DEFAULT_PASS: `${RABBITMQ_PASSWORD}
    ports: ["5672:5672", "15672:15672"]
    healthcheck:
      test: ["CMD", "rabbitmq-diagnostics", "-q", "ping"]
      interval: 10s
      timeout: 5s
      retries: 10
"@

Write-Utf8File (Join-Path $serviceRoot 'docker-compose.prod.yml') @"
services:
  $routeSegment-service:
    image: `${REGISTRY}/$routeSegment-service:`${IMAGE_TAG}
    restart: unless-stopped
    ports: ["$Port`:8080"]
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ASPNETCORE_URLS: http://+:8080
      ConnectionStrings__ServiceDb: Server=`${SQL_HOST};Database=$DatabaseName;User Id=`${SQL_USER};Password=`${SQL_PASSWORD};Encrypt=True;TrustServerCertificate=False
      RabbitMq__Host: `${RABBITMQ_HOST}
      RabbitMq__VirtualHost: `${RABBITMQ_VHOST}
      RabbitMq__Username: `${RABBITMQ_USER}
      RabbitMq__Password: `${RABBITMQ_PASSWORD}
      Database__ApplyChangesOnStartup: "false"
"@

Write-Utf8File (Join-Path $serviceRoot "$testsProject/$testsProject.csproj") @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" />
    <PackageReference Include="xunit" />
    <PackageReference Include="xunit.runner.visualstudio">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\$applicationProject\$applicationProject.csproj" />
    <ProjectReference Include="..\$domainProject\$domainProject.csproj" />
  </ItemGroup>
</Project>
"@

Write-Utf8File (Join-Path $serviceRoot "$testsProject/${entityName}Tests.cs") @"
using $domainProject;
using Xunit;

namespace $testsProject;

public sealed class ${entityName}Tests
{
    [Fact]
    public void NewRecordHasIdentityAndCreatedTimestamp()
    {
        var record = new $entityName { Code = "BASE-001" };
        Assert.NotEqual(Guid.Empty, record.Id);
        Assert.True(record.CreatedAtUtc <= DateTimeOffset.UtcNow);
    }
}
"@

$projectTypeGuid = '{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}'
$projectRows = @()
$configurationRows = @()
foreach ($project in @($apiProject, $applicationProject, $domainProject, $infrastructureProject, $testsProject)) {
    $guid = '{' + ([Guid]::NewGuid().ToString().ToUpperInvariant()) + '}'
    $relative = "$project\$project.csproj"
    $projectRows += "Project(`"$projectTypeGuid`") = `"$project`", `"$relative`", `"$guid`"`r`nEndProject"
    $configurationRows += "`t`t$guid.Debug|Any CPU.ActiveCfg = Debug|Any CPU`r`n`t`t$guid.Debug|Any CPU.Build.0 = Debug|Any CPU`r`n`t`t$guid.Release|Any CPU.ActiveCfg = Release|Any CPU`r`n`t`t$guid.Release|Any CPU.Build.0 = Release|Any CPU"
}

$solution = "Microsoft Visual Studio Solution File, Format Version 12.00`r`n# Visual Studio Version 17`r`nVisualStudioVersion = 17.0.31903.59`r`nMinimumVisualStudioVersion = 10.0.40219.1`r`n" +
    ($projectRows -join "`r`n") + "`r`nGlobal`r`n`tGlobalSection(SolutionConfigurationPlatforms) = preSolution`r`n`t`tDebug|Any CPU = Debug|Any CPU`r`n`t`tRelease|Any CPU = Release|Any CPU`r`n`tEndGlobalSection`r`n`tGlobalSection(ProjectConfigurationPlatforms) = postSolution`r`n" +
    ($configurationRows -join "`r`n") + "`r`n`tEndGlobalSection`r`nEndGlobal`r`n"
Write-Utf8File (Join-Path $serviceRoot "$Name.sln") $solution

Write-Utf8File (Join-Path $serviceRoot 'README.md') @"
# $Name

Clean Architecture service gồm Api, Application, Domain, Infrastructure và Tests.

- HTTP: `http://localhost:$Port`
- Database: `$DatabaseName`
- Gateway prefix: `/api/$routeSegment`
- Messaging: RabbitMQ qua `BuildingBlocks.Messaging`
"@

Write-Utf8File (Join-Path $serviceRoot 'CLAUDE.md') @"
# $Name project context

- Keep domain rules in `$domainProject`.
- Keep use cases and ports in `$applicationProject`.
- Keep SQL Server, RabbitMQ and external adapters in `$infrastructureProject`.
- Keep HTTP transport and composition root in `$apiProject`.
- Do not reference Infrastructure from Domain or Application.
"@

Write-Output "Created $Name at $serviceRoot"
