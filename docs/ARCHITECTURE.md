# QOne_SmartFactory architecture baseline

## Luồng tổng thể

```text
Web / Mobile / Shop-floor clients
                |
          API Gateway :5000
                |
  +-------------+------------------------------+
  | synchronous HTTP through Ocelot            |
  v                                             v
Domain microservices <---- RabbitMQ ----> background reactions
  |
  +-- database-per-service on SQL Server
  +-- /health/live and /health/ready
  +-- correlation ID: X-Correlation-ID
```

## Ranh giới layer

- **Domain**: entity, value object, domain rule; không phụ thuộc layer khác.
- **Application**: use case và interface/port; chỉ phụ thuộc Domain và Contracts.
- **Infrastructure**: EF Core, SQL Server, RabbitMQ, external adapters; implement port của Application.
- **Api**: HTTP transport, middleware và composition root; không chứa business rule.
- **Tests**: unit/integration tests theo boundary của service.

## Data ownership

Mỗi service sở hữu một database SQL Server riêng. Development dùng chung container SQL Server để tiết kiệm tài nguyên nhưng không được query chéo database. Giao tiếp dữ liệu giữa service dùng HTTP API hoặc integration event qua RabbitMQ.

## Service catalog

| Service | Gateway prefix | Dev port | Database |
|---|---:|---:|---|
| IdentityService | `/identity` | 5001 | QOneIdentityService |
| ConfigService | `/config` | 5002 | QOneConfigService |
| QualityService | `/quality` | 5003 | QOneQualityService |
| MeasurementService | `/measurement` | 5004 | QOneMeasurementService |
| GageService | `/gage` | 5005 | QOneGageService |
| AnalyticsService | `/analytics` | 5006 | QOneAnalyticsService |
| WorkflowService | `/workflow` | 5007 | QOneWorkflowService |
| NotificationService | `/notification` | 5008 | QOneNotificationService |
| DocumentService | `/document` | 5009 | QOneDocumentService |
| ProductionService | `/production` | 5010 | QOneProductionService |
| InventoryService | `/inventory` | 5011 | QOneInventoryService |
| AuditLoggingService | `/audit-logging` | 5012 | QOneAuditLoggingService |
| DataCollectionService | `/data-collection` | 5013 | QOneDataCollectionService |
| MesEdgeService | `/mes-edge` | 5014 | QOneMesEdgeService |
| MesHistorianService | `/mes-historian` | 5015 | QOneMesHistorianService |

## Production rules

- Dùng EF migrations trong CI/CD; tắt `Database:ApplyChangesOnStartup`.
- Không chia sẻ database schema hoặc DbContext giữa service.
- Không lưu secret trong appsettings hoặc Git; inject qua secret manager/environment.
- Chỉ public API Gateway; service và SQL/RabbitMQ nằm trong private network.
- Thay admin API key của Gateway bằng OAuth2/OIDC policy khi IdentityService hoàn thiện.
- Integration event phải version hóa và idempotent; thêm outbox/inbox trước khi xử lý nghiệp vụ thật.
