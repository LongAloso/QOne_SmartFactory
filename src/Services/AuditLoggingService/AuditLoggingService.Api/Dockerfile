FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/BuildingBlocks/BuildingBlocks.Contracts/BuildingBlocks.Contracts.csproj", "src/BuildingBlocks/BuildingBlocks.Contracts/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Messaging/BuildingBlocks.Messaging.csproj", "src/BuildingBlocks/BuildingBlocks.Messaging/"]
COPY ["src/BuildingBlocks/BuildingBlocks.Observability/BuildingBlocks.Observability.csproj", "src/BuildingBlocks/BuildingBlocks.Observability/"]
COPY ["src/Services/AuditLoggingService/AuditLoggingService.Domain/AuditLoggingService.Domain.csproj", "src/Services/AuditLoggingService/AuditLoggingService.Domain/"]
COPY ["src/Services/AuditLoggingService/AuditLoggingService.Application/AuditLoggingService.Application.csproj", "src/Services/AuditLoggingService/AuditLoggingService.Application/"]
COPY ["src/Services/AuditLoggingService/AuditLoggingService.Infrastructure/AuditLoggingService.Infrastructure.csproj", "src/Services/AuditLoggingService/AuditLoggingService.Infrastructure/"]
COPY ["src/Services/AuditLoggingService/AuditLoggingService.Api/AuditLoggingService.Api.csproj", "src/Services/AuditLoggingService/AuditLoggingService.Api/"]
RUN dotnet restore "src/Services/AuditLoggingService/AuditLoggingService.Api/AuditLoggingService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/AuditLoggingService/AuditLoggingService.Api"
RUN dotnet publish "AuditLoggingService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AuditLoggingService.Api.dll"]