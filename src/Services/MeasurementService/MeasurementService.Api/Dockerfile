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
COPY ["src/Services/MeasurementService/MeasurementService.Domain/MeasurementService.Domain.csproj", "src/Services/MeasurementService/MeasurementService.Domain/"]
COPY ["src/Services/MeasurementService/MeasurementService.Application/MeasurementService.Application.csproj", "src/Services/MeasurementService/MeasurementService.Application/"]
COPY ["src/Services/MeasurementService/MeasurementService.Infrastructure/MeasurementService.Infrastructure.csproj", "src/Services/MeasurementService/MeasurementService.Infrastructure/"]
COPY ["src/Services/MeasurementService/MeasurementService.Api/MeasurementService.Api.csproj", "src/Services/MeasurementService/MeasurementService.Api/"]
RUN dotnet restore "src/Services/MeasurementService/MeasurementService.Api/MeasurementService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/MeasurementService/MeasurementService.Api"
RUN dotnet publish "MeasurementService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MeasurementService.Api.dll"]