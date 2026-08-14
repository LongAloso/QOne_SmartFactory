# MeasurementService

Clean Architecture service gá»“m Api, Application, Domain, Infrastructure vÃ  Tests.

- HTTP: http://localhost:5004
- Database: $DatabaseName
- Gateway prefix: /api/measurement
- Messaging: RabbitMQ qua BuildingBlocks.Messaging
"@

Write-Utf8File (Join-Path C:\Users\LongAloso\Documents\ChatGPT\SmartFactory AI Platform\MeasurementService 'CLAUDE.md') @"
# MeasurementService project context

- Keep domain rules in $domainProject.
- Keep use cases and ports in $applicationProject.
- Keep SQL Server, RabbitMQ and external adapters in $infrastructureProject.
- Keep HTTP transport and composition root in $apiProject.
- Do not reference Infrastructure from Domain or Application.