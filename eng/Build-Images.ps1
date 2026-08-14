param(
    [string]$Registry = 'qone-smartfactory',
    [string]$Tag = 'dev'
)

$ErrorActionPreference = 'Stop'
$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$images = [ordered]@{
    'api-gateway' = 'src/Gateway/ApiGateway.Api/Dockerfile'
    'identity-service' = 'src/Services/IdentityService/IdentityService.Api/Dockerfile'
    'config-service' = 'src/Services/ConfigService/ConfigService.Api/Dockerfile'
    'quality-service' = 'src/Services/QualityService/QualityService.Api/Dockerfile'
    'measurement-service' = 'src/Services/MeasurementService/MeasurementService.Api/Dockerfile'
    'gage-service' = 'src/Services/GageService/GageService.Api/Dockerfile'
    'analytics-service' = 'src/Services/AnalyticsService/AnalyticsService.Api/Dockerfile'
    'workflow-service' = 'src/Services/WorkflowService/WorkflowService.Api/Dockerfile'
    'notification-service' = 'src/Services/NotificationService/NotificationService.Api/Dockerfile'
    'document-service' = 'src/Services/DocumentService/DocumentService.Api/Dockerfile'
    'production-service' = 'src/Services/ProductionService/ProductionService.Api/Dockerfile'
    'inventory-service' = 'src/Services/InventoryService/InventoryService.Api/Dockerfile'
    'audit-logging-service' = 'src/Services/AuditLoggingService/AuditLoggingService.Api/Dockerfile'
    'data-collection-service' = 'src/Services/DataCollectionService/DataCollectionService.Api/Dockerfile'
    'mes-edge-service' = 'src/Services/MesEdgeService/MesEdgeService.Api/Dockerfile'
    'mes-historian-service' = 'src/Services/MesHistorianService/MesHistorianService.Api/Dockerfile'
}

foreach ($image in $images.GetEnumerator()) {
    $imageName = "$Registry/$($image.Key):$Tag"
    docker build --file (Join-Path $repoRoot $image.Value) --tag $imageName $repoRoot
    if ($LASTEXITCODE -ne 0) { throw "Failed to build $imageName" }
}
