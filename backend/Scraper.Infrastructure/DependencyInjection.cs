using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scraper.Application.Interfaces;
using Scraper.Infrastructure.External;
using Scraper.Infrastructure.Options;
using Scraper.Infrastructure.Persistence;
using Scraper.Infrastructure.Services;

namespace Scraper.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(PostgresConnectionOptions.ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{PostgresConnectionOptions.ConnectionStringName}' was not found.");

        services.Configure<WorkerOptions>(configuration.GetSection(WorkerOptions.SectionName));
        services.Configure<PythonExtractorOptions>(configuration.GetSection(PythonExtractorOptions.SectionName));
        services.AddSingleton(new PostgresConnectionOptions(connectionString));
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsqlOptions => npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsqlOptions => npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)),
            ServiceLifetime.Scoped);
        services.AddHttpClient("PageFetcher", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddHttpClient("PythonExtractor", (serviceProvider, client) =>
        {
            var options = serviceProvider
                .GetRequiredService<Microsoft.Extensions.Options.IOptions<PythonExtractorOptions>>()
                .Value;

            client.Timeout = TimeSpan.FromSeconds(Math.Max(1, options.TimeoutSeconds));
        });
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IPromptLibraryService, PromptLibraryService>();
        services.AddScoped<IPromptLibrarySeedService, PromptLibrarySeedService>();
        services.AddScoped<IPricingAnalysisService, PricingAnalysisService>();
        services.AddScoped<IPricingAnalysisSeedService, PricingAnalysisSeedService>();
        services.AddScoped<ISourceService, SourceService>();
        services.AddScoped<IJobService, JobService>();
        services.AddScoped<IResultService, ResultService>();
        services.AddScoped<IJobPollingService, JobPollingService>();
        services.AddScoped<IStaleJobRecoveryService, StaleJobRecoveryService>();
        services.AddScoped<IJobExecutor, JobExecutor>();
        services.AddTransient<HttpClientPageFetcher>();
        services.AddTransient<PlaywrightPageFetcher>();
        services.AddScoped<IPageFetcherFactory, PageFetcherFactory>();
        services.AddScoped<IExtractionOrchestrator, ExtractionOrchestrator>();
        services.AddScoped<IDeterministicExtractionService, DeterministicExtractionService>();
        services.AddScoped<IAiExtractionService, AiExtractionService>();
        services.AddScoped<ICompanySyncExecutionService, CompanySyncExecutionService>();
        services.AddScoped<IResultPersistenceService, ResultPersistenceService>();
        services.AddScoped<ICompanyLocationPersistenceService, CompanyLocationPersistenceService>();
        services.AddScoped<IPythonExtractionClient, PythonExtractionClient>();

        return services;
    }
}
