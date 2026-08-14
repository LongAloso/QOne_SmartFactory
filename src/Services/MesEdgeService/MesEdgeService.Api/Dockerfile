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
COPY ["src/Services/MesEdgeService/MesEdgeService.Domain/MesEdgeService.Domain.csproj", "src/Services/MesEdgeService/MesEdgeService.Domain/"]
COPY ["src/Services/MesEdgeService/MesEdgeService.Application/MesEdgeService.Application.csproj", "src/Services/MesEdgeService/MesEdgeService.Application/"]
COPY ["src/Services/MesEdgeService/MesEdgeService.Infrastructure/MesEdgeService.Infrastructure.csproj", "src/Services/MesEdgeService/MesEdgeService.Infrastructure/"]
COPY ["src/Services/MesEdgeService/MesEdgeService.Api/MesEdgeService.Api.csproj", "src/Services/MesEdgeService/MesEdgeService.Api/"]
RUN dotnet restore "src/Services/MesEdgeService/MesEdgeService.Api/MesEdgeService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/MesEdgeService/MesEdgeService.Api"
RUN dotnet publish "MesEdgeService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "MesEdgeService.Api.dll"]