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
COPY ["src/Services/DataCollectionService/DataCollectionService.Domain/DataCollectionService.Domain.csproj", "src/Services/DataCollectionService/DataCollectionService.Domain/"]
COPY ["src/Services/DataCollectionService/DataCollectionService.Application/DataCollectionService.Application.csproj", "src/Services/DataCollectionService/DataCollectionService.Application/"]
COPY ["src/Services/DataCollectionService/DataCollectionService.Infrastructure/DataCollectionService.Infrastructure.csproj", "src/Services/DataCollectionService/DataCollectionService.Infrastructure/"]
COPY ["src/Services/DataCollectionService/DataCollectionService.Api/DataCollectionService.Api.csproj", "src/Services/DataCollectionService/DataCollectionService.Api/"]
RUN dotnet restore "src/Services/DataCollectionService/DataCollectionService.Api/DataCollectionService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/DataCollectionService/DataCollectionService.Api"
RUN dotnet publish "DataCollectionService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DataCollectionService.Api.dll"]