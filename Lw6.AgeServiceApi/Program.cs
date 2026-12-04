using Lw6.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var portText = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(portText))
{
    if (!int.TryParse(portText, out var port) || port is < 1 or > 65535)
        throw new InvalidOperationException("PORT must be between 1 and 65535.");
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}
builder.Services.AddTransient<AgeService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "AgeService — ЛР6, варіант 24",
    Version = "v1",
    Description = "Перевірка повноліття та кількості років до навчального порога. " +
        "Поріг 60 — параметр прикладу, а не юридична консультація."
}));
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapGet("/health/ready", () => Results.Ok(new { status = "Healthy", service = "AgeService" }))
    .WithTags("Health");
app.MapGet("/api/age/is-adult", (int age, AgeService service) =>
{
    try { return Results.Ok(new AdultResponse(age, service.IsAdult(age))); }
    catch (ArgumentOutOfRangeException) { return Results.BadRequest(new ErrorResponse("Вік має бути в межах 0–120.")); }
}).WithTags("AgeService").WithSummary("Визначити, чи виповнилося 18 років")
    .Produces<AdultResponse>().Produces<ErrorResponse>(400);
app.MapGet("/api/age/years-to-retirement", (int age, int? retirementAge, AgeService service) =>
{
    var threshold = retirementAge ?? AgeService.DefaultRetirementAge;
    try { return Results.Ok(new RetirementResponse(age, threshold, service.YearsToRetirement(age, threshold))); }
    catch (ArgumentOutOfRangeException) { return Results.BadRequest(new ErrorResponse("Вік має бути 0–120, навчальний поріг — 18–120.")); }
}).WithTags("AgeService").WithSummary("Роки до навчального вікового порога")
    .Produces<RetirementResponse>().Produces<ErrorResponse>(400);
app.Run();

public record AdultResponse(int Age, bool IsAdult);
public record RetirementResponse(int Age, int RetirementAge, int YearsToRetirement);
public record ErrorResponse(string Error);
