# Docker packaging and deployment

## Quy ước image

Mỗi executable service có một multi-stage Dockerfile đặt trong project `*.Api`. Build context luôn là repository root vì service cần `Directory.Build.props`, `Directory.Packages.props` và các project `BuildingBlocks`.

```powershell
docker build `
  -f src/Services/QualityService/QualityService.Api/Dockerfile `
  -t qone-smartfactory/quality-service:dev `
  .
```

Script `eng/Build-Images.ps1` đóng gói đồng loạt API Gateway và toàn bộ service.

## Development topology

File `deploy/docker-compose.dev.yml` có ba nhóm:

- Docker Compose project: `qone-smartfactory`.
- Container dùng prefix `qone-smartfactory-`, ví dụ `qone-smartfactory-api-gateway` và `qone-smartfactory-identity-service`.
- Image development dùng namespace `qone-smartfactory`, ví dụ `qone-smartfactory/identity-service:dev`.

- Không profile: Gateway, Identity, Config, Audit Logging, SQL Server và RabbitMQ.
- Profile `full`: các business service còn lại.
- Profile `edge`: MES Edge và MES Historian.

Development dùng một SQL Server container nhưng connection string trỏ đến database riêng cho từng service. Đây chỉ là chia sẻ SQL instance; service không được truy vấn chéo database.

## Biến môi trường

Tạo `deploy/.env` từ `.env.example`. Các biến quan trọng:

- `SQL_SA_PASSWORD`: chỉ dùng development container.
- `RABBITMQ_USER`, `RABBITMQ_PASSWORD`: credentials message broker.
- `GATEWAY_ADMIN_API_KEY`: bảo vệ API quản trị route.
- `REGISTRY`, `IMAGE_TAG`: tên image production.
- `SQL_HOST`, `SQL_USER`, `SQL_PASSWORD`: SQL Server external trong production.
- `RABBITMQ_HOST`, `RABBITMQ_VHOST`: RabbitMQ external/private.
- `GATEWAY_PUBLIC_URL`: public URL dùng bởi Ocelot.

Không commit file `.env`.

## Chạy riêng một service

Mỗi service có `docker-compose.dev.yml` và `docker-compose.prod.yml` riêng theo đúng cấu trúc onboarding:

```powershell
Copy-Item deploy/.env.example src/Services/IdentityService/.env
docker compose --env-file src/Services/IdentityService/.env -f src/Services/IdentityService/docker-compose.dev.yml up --build
```

Các compose riêng dùng cổng SQL Server 1433 và RabbitMQ 5672/15672, nên không chạy nhiều bộ standalone cùng lúc. Khi cần nhiều service, dùng compose tổng trong `deploy`.

## Production

`deploy/docker-compose.prod.yml` không khởi tạo SQL Server hoặc RabbitMQ. Hai hạ tầng này phải được quản lý bên ngoài, đặt trong private network và có backup/monitoring độc lập.

Trước khi phát hành:

1. Build và scan image.
2. Push image bất biến bằng version/commit SHA; không dựa vào `latest`.
3. Chạy EF migration theo từng database bằng pipeline job.
4. Inject secret từ secret manager.
5. Chỉ publish API Gateway; không publish port của internal service.
6. Thêm resource limit, centralized logs, metrics và tracing theo nền tảng triển khai.
