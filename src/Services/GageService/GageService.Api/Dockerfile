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
COPY ["src/Services/GageService/GageService.Domain/GageService.Domain.csproj", "src/Services/GageService/GageService.Domain/"]
COPY ["src/Services/GageService/GageService.Application/GageService.Application.csproj", "src/Services/GageService/GageService.Application/"]
COPY ["src/Services/GageService/GageService.Infrastructure/GageService.Infrastructure.csproj", "src/Services/GageService/GageService.Infrastructure/"]
COPY ["src/Services/GageService/GageService.Api/GageService.Api.csproj", "src/Services/GageService/GageService.Api/"]
RUN dotnet restore "src/Services/GageService/GageService.Api/GageService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/GageService/GageService.Api"
RUN dotnet publish "GageService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GageService.Api.dll"]