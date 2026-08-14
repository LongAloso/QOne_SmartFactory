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
COPY ["src/Services/MesHistorianService/MesHistorianService.Domain/MesHistorianService.Domain.csproj", "src/Services/MesHistorianService/MesHistorianService.Domain/"]
COPY ["src/Services/MesHistorianService/MesHistorianService.Application/MesHistorianService.Application.csproj", "src/Services/MesHistorianService/MesHistorianService.Application/"]
COPY ["src/Services/MesHistorianService/MesHistorianService.Infrastructure/MesHistorianService.Infrastructure.csproj", "src/Services/MesHistorianService/MesHistorianService.Infrastructure/"]
COPY ["src/Services/MesHistorianService/MesHistorianService.Api/MesHistorianService.Api.csproj", "src/Services/MesHistorianService/MesHistorianService.Api/"]
RUN dotnet restore "src/Services/MesHistorianService/MesHistorianService.Api/MesHistorianService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/MesHistorianService/MesHistorianService.Api"
RUN dotnet publish "MesHistorianService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MesHistorianService.Api.dll"]