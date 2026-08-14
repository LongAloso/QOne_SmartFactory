# QOne API Gateway

Base API Gateway cho hệ thống microservices, sử dụng ASP.NET Core 8, Ocelot và SQL Server.

## Cấu trúc

```text
src/Gateway/
├─ ApiGateway.Api/
│  ├─ ConfigCenter/          # CRUD route và lưu cấu hình trong SQL Server
│  ├─ Configuration/         # Strongly typed options
│  ├─ Middleware/            # Correlation ID, exception, admin API key
│  ├─ Properties/
│  ├─ Dockerfile
│  ├─ ocelot.json            # Cấu hình fallback
│  └─ ocelot.runtime.json    # Sinh tự động từ SQL Server
├─ ApiGateway.Tests/
├─ ApiGateway.sln
├─ docker-compose.dev.yml
└─ docker-compose.prod.yml
```

## Chạy bằng Visual Studio

1. Mở `ApiGateway.sln` bằng Visual Studio 2022 có workload **ASP.NET and web development** và .NET 8 SDK.
2. Đặt `ApiGateway.Api` làm Startup Project.
3. Mặc định Development dùng SQL Server LocalDB. Có thể đổi `ConnectionStrings:GatewayDb` bằng User Secrets.
4. Đổi admin key bằng User Secrets:

```powershell
dotnet user-secrets set "Gateway:AdminApiKey" "your-long-random-key" --project ApiGateway.Api
```

5. Chạy profile `https`, mở `/swagger`, `/health/live` hoặc `/health/ready`.

## Chạy bằng Docker Compose

```powershell
Copy-Item .env.example .env
# Sửa toàn bộ secret trong .env trước khi chạy
docker compose -f docker-compose.dev.yml up --build
```

## Quản trị route

Các endpoint dưới `/api/config/routes` yêu cầu header `X-Gateway-Admin-Key`:

- `GET /api/config/routes`
- `POST /api/config/routes`
- `PUT /api/config/routes/{id}`
- `DELETE /api/config/routes/{id}`
- `POST /api/config/routes/reload`

Mỗi thay đổi được lưu trong bảng `GatewayRoutes`, sau đó ghi nguyên tử sang `ocelot.runtime.json`. Ocelot theo dõi file này với `reloadOnChange`.

Ví dụ payload:

```json
{
  "name": "quality-service",
  "upstreamPathTemplate": "/quality/{everything}",
  "downstreamPathTemplate": "/api/{everything}",
  "downstreamHost": "quality-service",
  "downstreamPort": 8080,
  "downstreamScheme": "http",
  "upstreamHttpMethods": "GET,POST,PUT,PATCH,DELETE",
  "priority": 1,
  "isEnabled": true
}
```

## Production checklist

- Không commit `.env`, connection string hoặc admin key.
- Tắt `ApplyDatabaseChangesOnStartup`; quản lý schema bằng migration trong pipeline.
- Đặt TLS tại reverse proxy/load balancer và giới hạn mạng truy cập `/api/config`.
- Thay API key middleware bằng OAuth2/OIDC và policy authorization khi tích hợp IdentityService.
- Pin digest của SQL Server/container image trong môi trường kiểm soát chặt.

