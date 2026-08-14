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
COPY ["src/Services/WorkflowService/WorkflowService.Domain/WorkflowService.Domain.csproj", "src/Services/WorkflowService/WorkflowService.Domain/"]
COPY ["src/Services/WorkflowService/WorkflowService.Application/WorkflowService.Application.csproj", "src/Services/WorkflowService/WorkflowService.Application/"]
COPY ["src/Services/WorkflowService/WorkflowService.Infrastructure/WorkflowService.Infrastructure.csproj", "src/Services/WorkflowService/WorkflowService.Infrastructure/"]
COPY ["src/Services/WorkflowService/WorkflowService.Api/WorkflowService.Api.csproj", "src/Services/WorkflowService/WorkflowService.Api/"]
RUN dotnet restore "src/Services/WorkflowService/WorkflowService.Api/WorkflowService.Api.csproj"
COPY . .
WORKDIR "/src/src/Services/WorkflowService/WorkflowService.Api"
RUN dotnet publish "WorkflowService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WorkflowService.Api.dll"]