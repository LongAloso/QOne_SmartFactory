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
COPY ["src/Services/QualityService/QualityService.Domain/QualityService.Domain.csproj", "src/Services/QualityService/QualityService.Domain/"]
COPY ["src/Services/QualityService/QualityService.Application/QualityService.Application.csproj", "src/Services/QualityService/QualityService.Application/"]
COPY ["src/Services/QualityService/QualityService.Infrastructure/QualityService.Infrastructure.csproj", "src/Services/QualityService/QualityService.Infrastructure/"]
COPY ["src/Services/QualityService/QualityService.Api/QualityService.Api.csproj", "src/Services/QualityService/QualityService.Api/"]
RUN dotnet restore "src/Services/QualityService/QualityService.Api/QualityService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/QualityService/QualityService.Api"
RUN dotnet publish "QualityService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "QualityService.Api.dll"]