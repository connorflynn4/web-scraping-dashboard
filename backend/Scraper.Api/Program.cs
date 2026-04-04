using System.Text.Json;
using System.Text.Json.Serialization;
using Scraper.Application;
using Scraper.Api.Middleware;
using Scraper.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false));
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Scraper Admin API", Version = "v1" });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var promptLibrarySeedService = scope.ServiceProvider.GetRequiredService<Scraper.Application.Interfaces.IPromptLibrarySeedService>();
    await promptLibrarySeedService.SeedAsync(CancellationToken.None);

    var seedService = scope.ServiceProvider.GetRequiredService<Scraper.Application.Interfaces.IPricingAnalysisSeedService>();
    await seedService.SeedAsync(CancellationToken.None);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
