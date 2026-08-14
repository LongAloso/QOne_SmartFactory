using GageService.Application;
using GageService.Infrastructure;
using GageService.Api.Contracts;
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
app.MapGet("/", () => Results.Ok(new { service = "GageService", status = "ready" }));
app.MapGet("/api/gage/records", async (GageRecordService service, CancellationToken cancellationToken) =>
    Results.Ok(await service.GetAllAsync(cancellationToken)));
app.MapPost("/api/gage/records", async (CreateRecordRequest request, GageRecordService service, CancellationToken cancellationToken) =>
    Results.Created("/api/gage/records", await service.CreateAsync(request.Code, request.Description, cancellationToken)));

if (app.Configuration.GetValue("Database:ApplyChangesOnStartup", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<GageServiceDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await app.RunAsync();

public partial class Program;
