# Development flow

## Luồng synchronous

1. Client gọi prefix public trên API Gateway, ví dụ `/quality/records`.
2. Ocelot ánh xạ sang `quality-service:8080/api/quality/records`.
3. Api layer validate transport model và gọi Application use case.
4. Application chỉ làm việc qua interface repository/port.
5. Infrastructure thực thi port bằng EF Core và database của QualityService.
6. `X-Correlation-ID` được giữ xuyên suốt request để truy vết.

## Luồng asynchronous

1. Service hoàn tất transaction nghiệp vụ.
2. Integration event kế thừa `IntegrationEvent` được publish qua MassTransit/RabbitMQ.
3. Consumer ở service khác xử lý event theo kiểu eventually consistent.
4. Production implementation cần outbox/inbox, retry policy, dead-letter queue và idempotency.

## Thêm nghiệp vụ mới

- Domain: thêm entity/value object/domain rule.
- Application: thêm command/query/use case và interface cần thiết.
- Infrastructure: implement repository, external client hoặc message consumer.
- Api: thêm endpoint/controller và request/response DTO.
- Tests: ưu tiên unit test Domain/Application, sau đó integration test SQL/RabbitMQ.

Không đưa model dùng chung của business domain vào `BuildingBlocks`. Chỉ shared technical contracts hoặc integration-event schema thực sự ổn định mới được chia sẻ.

