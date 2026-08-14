using System.Threading.RateLimiting;
using ApiGateway.Api.ConfigCenter;
using ApiGateway.Api.ConfigCenter.Persistence;
using ApiGateway.Api.ConfigCenter.Services;
using ApiGateway.Api.Configuration;
using ApiGateway.Api.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
    .AddJsonFile("ocelot.runtime.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

var connectionString = builder.Configuration.GetConnectionString("GatewayDb")
    ?? throw new InvalidOperationException("ConnectionStrings:GatewayDb is required.");

builder.Services.Configure<GatewayOptions>(builder.Configuration.GetSection(GatewayOptions.SectionName));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "QOne API Gateway Config API", Version = "v1" });
    options.AddSecurityDefinition("GatewayAdminKey", new OpenApiSecurityScheme
    {
        Name = "X-Gateway-Admin-Key",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Description = "Admin key used only for /api/config endpoints."
    });
});

builder.Services.AddDbContext<GatewayDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(5)));
builder.Services.AddHealthChecks().AddDbContextCheck<GatewayDbContext>("sql-server");
builder.Services.AddScoped<RouteConfigurationService>();
builder.Services.AddHostedService<DatabaseInitializerHostedService>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<AdminApiKeyMiddleware>();
app.UseRouting();
#pragma warning disable ASP0014 // Execute local endpoints before Ocelot's terminal proxy pipeline.
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
    endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = _ => true });
});
#pragma warning restore ASP0014
await app.UseOcelot();
await app.RunAsync();

public partial class Program;
