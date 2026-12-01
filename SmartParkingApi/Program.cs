using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Driver;
using SmartParkingApi.Health;
using SmartParkingApi.Repositories;
using SmartParkingApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Railway supplies PORT. Listen on every interface inside the container.
var portValue = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(portValue))
{
    if (!int.TryParse(portValue, out var port) || port is < 1 or > 65535)
        throw new InvalidOperationException("PORT must be a number between 1 and 65535.");
    builder.WebHost.ConfigureKestrel(options => options.ListenAnyIP(port));
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks()
    .AddCheck<MongoReadinessCheck>("mongodb", tags: ["ready"], timeout: TimeSpan.FromSeconds(5));

builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var settings = MongoClientSettings.FromConnectionString(
        builder.Configuration["MongoDb:ConnectionString"] ?? "mongodb://localhost:27017");
    settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);
    settings.ConnectTimeout = TimeSpan.FromSeconds(3);
    return new MongoClient(settings);
});
builder.Services.AddSingleton<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(
        builder.Configuration["MongoDb:DatabaseName"] ?? "smart_parking_db"));

builder.Services.AddScoped<IParkingZoneRepository, MongoParkingZoneRepository>();
builder.Services.AddScoped<IVehicleEntryRepository, MongoVehicleEntryRepository>();
builder.Services.AddScoped<IParkingTicketRepository, MongoParkingTicketRepository>();
builder.Services.AddScoped<IParkingTicketService, ParkingTicketService>();
builder.Services.AddScoped<IParkingZoneService, ParkingZoneService>();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready")
});
app.MapControllers();
app.Run();

public partial class Program { }
