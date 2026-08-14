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
COPY ["src/Services/AnalyticsService/AnalyticsService.Domain/AnalyticsService.Domain.csproj", "src/Services/AnalyticsService/AnalyticsService.Domain/"]
COPY ["src/Services/AnalyticsService/AnalyticsService.Application/AnalyticsService.Application.csproj", "src/Services/AnalyticsService/AnalyticsService.Application/"]
COPY ["src/Services/AnalyticsService/AnalyticsService.Infrastructure/AnalyticsService.Infrastructure.csproj", "src/Services/AnalyticsService/AnalyticsService.Infrastructure/"]
COPY ["src/Services/AnalyticsService/AnalyticsService.Api/AnalyticsService.Api.csproj", "src/Services/AnalyticsService/AnalyticsService.Api/"]
RUN dotnet restore "src/Services/AnalyticsService/AnalyticsService.Api/AnalyticsService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/AnalyticsService/AnalyticsService.Api"
RUN dotnet publish "AnalyticsService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AnalyticsService.Api.dll"]