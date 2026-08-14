# DataCollectionService

Clean Architecture service gá»“m Api, Application, Domain, Infrastructure vÃ  Tests.

- HTTP: http://localhost:5013
- Database: $DatabaseName
- Gateway prefix: /api/data-collection
- Messaging: RabbitMQ qua BuildingBlocks.Messaging
"@

Write-Utf8File (Join-Path C:\Users\LongAloso\Documents\ChatGPT\SmartFactory AI Platform\DataCollectionService 'CLAUDE.md') @"
# DataCollectionService project context

- Keep domain rules in $domainProject.
- Keep use cases and ports in $applicationProject.
- Keep SQL Server, RabbitMQ and external adapters in $infrastructureProject.
- Keep HTTP transport and composition root in $apiProject.
- Do not reference Infrastructure from Domain or Application.