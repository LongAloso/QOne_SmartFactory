FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/Gateway/ApiGateway.Api/ApiGateway.Api.csproj", "src/Gateway/ApiGateway.Api/"]
RUN dotnet restore "src/Gateway/ApiGateway.Api/ApiGateway.Api.csproj"
COPY . .
WORKDIR "/src/src/Gateway/ApiGateway.Api"
RUN dotnet publish "ApiGateway.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiGateway.Api.dll"]
