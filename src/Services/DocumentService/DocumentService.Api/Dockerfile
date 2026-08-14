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
COPY ["src/Services/DocumentService/DocumentService.Domain/DocumentService.Domain.csproj", "src/Services/DocumentService/DocumentService.Domain/"]
COPY ["src/Services/DocumentService/DocumentService.Application/DocumentService.Application.csproj", "src/Services/DocumentService/DocumentService.Application/"]
COPY ["src/Services/DocumentService/DocumentService.Infrastructure/DocumentService.Infrastructure.csproj", "src/Services/DocumentService/DocumentService.Infrastructure/"]
COPY ["src/Services/DocumentService/DocumentService.Api/DocumentService.Api.csproj", "src/Services/DocumentService/DocumentService.Api/"]
RUN dotnet restore "src/Services/DocumentService/DocumentService.Api/DocumentService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/DocumentService/DocumentService.Api"
RUN dotnet publish "DocumentService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DocumentService.Api.dll"]