using AnalyticsService.Application;
using AnalyticsService.Infrastructure;
using AnalyticsService.Api.Contracts;
using BuildingBlocks.Observability;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddServiceDefaults();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapServiceDefaults();
app.MapGet("/", () => Results.Ok(new { service = "AnalyticsService", status = "ready" }));
app.MapGet("/api/analytics/records", async (AnalyticsRecordService service, CancellationToken cancellationToken) =>
    Results.Ok(await service.GetAllAsync(cancellationToken)));
app.MapPost("/api/analytics/records", async (CreateRecordRequest request, AnalyticsRecordService service, CancellationToken cancellationToken) =>
    Results.Created("/api/analytics/records", await service.CreateAsync(request.Code, request.Description, cancellationToken)));

if (app.Configuration.GetValue("Database:ApplyChangesOnStartup", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AnalyticsServiceDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await app.RunAsync();

public partial class Program;
