using IdentityService.Application;
using IdentityService.Infrastructure;
using IdentityService.Api.Contracts;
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
app.MapGet("/", () => Results.Ok(new { service = "IdentityService", status = "ready" }));
app.MapGet("/api/identity/records", async (IdentityRecordService service, CancellationToken cancellationToken) =>
    Results.Ok(await service.GetAllAsync(cancellationToken)));
app.MapPost("/api/identity/records", async (CreateRecordRequest request, IdentityRecordService service, CancellationToken cancellationToken) =>
    Results.Created("/api/identity/records", await service.CreateAsync(request.Code, request.Description, cancellationToken)));

if (app.Configuration.GetValue("Database:ApplyChangesOnStartup", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<IdentityServiceDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

await app.RunAsync();

public partial class Program;
