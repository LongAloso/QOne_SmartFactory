using DataCollectionService.Application;
using DataCollectionService.Infrastructure;
using DataCollectionService.Api.Contracts;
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
app.MapGet("/", () => Results.Ok(new { service = "DataCollectionService", status = "ready" }));
app.MapGet("/api/data-collection/records", async (DataCollectionRecordService service, CancellationToken cancellationToken) =>
    Results.Ok(await service.GetAllAsync(cancellationToken)));
app.MapPost("/api/data-collection/records", async (CreateRecordRequest request, DataCollectionRecordService service, CancellationToken cancellationToken) =>
    Results.Created("/api/data-collection/records", await service.CreateAsync(request.Code, request.Description, cancellationToken)));

if (app.Configuration.GetValue("Database:ApplyChangesOnStartup", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<DataCollectionServiceDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await app.RunAsync();

public partial class Program;
