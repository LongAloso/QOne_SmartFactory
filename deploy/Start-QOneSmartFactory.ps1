[CmdletBinding()]
param(
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$composeFile = Join-Path $PSScriptRoot 'docker-compose.dev.yml'
$envFile = Join-Path $PSScriptRoot '.env'

if (-not (Test-Path -LiteralPath $envFile)) {
    throw "Missing environment file: $envFile"
}

docker version *> $null
if ($LASTEXITCODE -ne 0) {
    throw 'Docker Engine is not available. Start or restart Docker Desktop first.'
}

$composeArgs = @(
    'compose'
    '--env-file', $envFile
    '-f', $composeFile
    '--profile', 'full'
    '--profile', 'edge'
)

$buildServices = @(
    'config-service'
    'document-service'
    'gage-service'
    'identity-service'
    'measurement-service'
    'quality-service'
    'workflow-service'
    'analytics-service'
    'data-collection-service'
    'notification-service'
    'api-gateway'
    'inventory-service'
    'mes-historian-service'
    'audit-logging-service'
    'mes-edge-service'
    'production-service'
)

Push-Location $projectRoot
try {
    if (-not $SkipBuild) {
        foreach ($service in $buildServices) {
            Write-Host "Building $service..." -ForegroundColor Cyan
            & docker @composeArgs build $service
            if ($LASTEXITCODE -ne 0) {
                throw "Docker build failed for $service."
            }
        }
    }

    Write-Host 'Starting QOne SmartFactory...' -ForegroundColor Green
    & docker @composeArgs up -d --no-build
    if ($LASTEXITCODE -ne 0) {
        throw 'Docker Compose failed to start the stack.'
    }

    & docker @composeArgs ps
}
finally {
    Pop-Location
}
