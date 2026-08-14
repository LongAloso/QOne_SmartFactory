$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$services = @(
    @{ Name='IdentityService'; Container='identity-service'; Port=5001 },
    @{ Name='ConfigService'; Container='config-service'; Port=5002 },
    @{ Name='QualityService'; Container='quality-service'; Port=5003 },
    @{ Name='MeasurementService'; Container='measurement-service'; Port=5004 },
    @{ Name='GageService'; Container='gage-service'; Port=5005 },
    @{ Name='AnalyticsService'; Container='analytics-service'; Port=5006 },
    @{ Name='WorkflowService'; Container='workflow-service'; Port=5007 },
    @{ Name='NotificationService'; Container='notification-service'; Port=5008 },
    @{ Name='DocumentService'; Container='document-service'; Port=5009 },
    @{ Name='ProductionService'; Container='production-service'; Port=5010 },
    @{ Name='InventoryService'; Container='inventory-service'; Port=5011 },
    @{ Name='AuditLoggingService'; Container='audit-logging-service'; Port=5012 },
    @{ Name='DataCollectionService'; Container='data-collection-service'; Port=5013 },
    @{ Name='MesEdgeService'; Container='mes-edge-service'; Port=5014 },
    @{ Name='MesHistorianService'; Container='mes-historian-service'; Port=5015 }
)

foreach ($service in $services) {
    $name = $service.Name
    $container = $service.Container
    $port = $service.Port
    $database = "QOne$name"
    $serviceRoot = Join-Path $repoRoot $name
    $dev = @"
services:
  $container`:
    build:
      context: ..
      dockerfile: $name/$name.Api/Dockerfile
    ports: ["$port`:8080"]
    environment:
      ASPNETCORE_ENVIRONMENT: Development
      ASPNETCORE_URLS: http://+:8080
      ConnectionStrings__ServiceDb: Server=sqlserver,1433;Database=$database;User Id=sa;Password=`${SQL_SA_PASSWORD};TrustServerCertificate=True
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
    $prod = @"
services:
  $container`:
    image: `${REGISTRY}/$container`:`${IMAGE_TAG}
    restart: unless-stopped
    ports: ["$port`:8080"]
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ASPNETCORE_URLS: http://+:8080
      ConnectionStrings__ServiceDb: Server=`${SQL_HOST};Database=$database;User Id=`${SQL_USER};Password=`${SQL_PASSWORD};Encrypt=True;TrustServerCertificate=False
      RabbitMq__Host: `${RABBITMQ_HOST}
      RabbitMq__VirtualHost: `${RABBITMQ_VHOST}
      RabbitMq__Username: `${RABBITMQ_USER}
      RabbitMq__Password: `${RABBITMQ_PASSWORD}
      Database__ApplyChangesOnStartup: "false"
"@
    [System.IO.File]::WriteAllText((Join-Path $serviceRoot 'docker-compose.dev.yml'), $dev, [System.Text.UTF8Encoding]::new($false))
    [System.IO.File]::WriteAllText((Join-Path $serviceRoot 'docker-compose.prod.yml'), $prod, [System.Text.UTF8Encoding]::new($false))
}

Write-Output "Synchronized compose files for $($services.Count) services."
