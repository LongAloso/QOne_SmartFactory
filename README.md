# QOne_SmartFactory Platform

Khung microservices .NET 8 theo tài liệu onboarding: Clean Architecture cho từng service, Ocelot API Gateway, SQL Server database-per-service, RabbitMQ và Docker Compose.

## Mở bằng Visual Studio

- Toàn hệ thống: mở `QOne_SmartFactory.sln`.
- Nếu Visual Studio hiển thị `0 of 80 projects`, đóng Visual Studio và chạy `Open-QOne_SmartFactory.cmd`; xem `docs/TROUBLESHOOTING.md` để sửa SDK vĩnh viễn.
- Làm riêng một service: mở `<Service>/<Service>.sln`.
- Cài Visual Studio 2022 với workload **ASP.NET and web development** và .NET 8 SDK.
- Có thể cấu hình nhiều Startup Projects: ApiGateway và các service đang phát triển.

## Chạy Docker

```powershell
Copy-Item deploy/.env.example deploy/.env
# Thay toàn bộ password/key trong deploy/.env

# Core: Gateway + Identity + Config + Audit Logging + SQL Server + RabbitMQ
docker compose --env-file deploy/.env -f deploy/docker-compose.dev.yml up --build

# Toàn bộ business services
docker compose --env-file deploy/.env -f deploy/docker-compose.dev.yml --profile full up --build

# Thêm MES Edge và Historian
docker compose --env-file deploy/.env -f deploy/docker-compose.dev.yml --profile full --profile edge up --build
```

Điểm truy cập:

- API Gateway: `http://localhost:5000`
- RabbitMQ Management: `http://localhost:15672`
- SQL Server: `localhost,1433`
- Service trực tiếp: cổng 5001–5015 theo `docs/ARCHITECTURE.md`.

Ví dụ qua Gateway:

```http
GET http://localhost:5000/quality/records
POST http://localhost:5000/quality/records
Content-Type: application/json

{"code":"QC-001","description":"Base quality record"}
```

## Đóng gói image

```powershell
powershell -ExecutionPolicy Bypass -File eng/Build-Images.ps1 -Registry qone-smartfactory -Tag dev
```

Production dùng `deploy/docker-compose.prod.yml`; SQL Server và RabbitMQ phải là hạ tầng external/private. Không dùng `EnsureCreated` trong production—hãy bổ sung migration theo từng service và chạy trong pipeline.

## Tạo service mới

```powershell
powershell -ExecutionPolicy Bypass -File eng/New-QOneService.ps1 -Name MaintenanceService -Port 5016
powershell -ExecutionPolicy Bypass -File eng/Refresh-RootSolution.ps1
```

Xem chi tiết boundary, catalog service và quy tắc dữ liệu tại `docs/ARCHITECTURE.md`.
