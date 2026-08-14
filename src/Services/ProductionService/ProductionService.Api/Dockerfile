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
COPY ["src/Services/ProductionService/ProductionService.Domain/ProductionService.Domain.csproj", "src/Services/ProductionService/ProductionService.Domain/"]
COPY ["src/Services/ProductionService/ProductionService.Application/ProductionService.Application.csproj", "src/Services/ProductionService/ProductionService.Application/"]
COPY ["src/Services/ProductionService/ProductionService.Infrastructure/ProductionService.Infrastructure.csproj", "src/Services/ProductionService/ProductionService.Infrastructure/"]
COPY ["src/Services/ProductionService/ProductionService.Api/ProductionService.Api.csproj", "src/Services/ProductionService/ProductionService.Api/"]
RUN dotnet restore "src/Services/ProductionService/ProductionService.Api/ProductionService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/ProductionService/ProductionService.Api"
RUN dotnet publish "ProductionService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProductionService.Api.dll"]