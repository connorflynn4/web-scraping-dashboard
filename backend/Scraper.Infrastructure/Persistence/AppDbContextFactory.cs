using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Scraper.Infrastructure.Persistence;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Development";

        var apiProjectPath = ResolveApiProjectPath();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString(PostgresConnectionOptions.ConnectionStringName)
            ?? "Host=localhost;Port=5432;Database=scraperdb;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(
            connectionString,
            npgsqlOptions => npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));

        return new AppDbContext(optionsBuilder.Options);
    }

    private static string ResolveApiProjectPath()
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var candidatePaths = new[]
        {
            Path.Combine(currentDirectory, "Scraper.Api"),
            Path.Combine(currentDirectory, "..", "Scraper.Api"),
            Path.Combine(currentDirectory, "..", "..", "Scraper.Api")
        };

        var apiPath = candidatePaths.FirstOrDefault(path =>
            File.Exists(Path.GetFullPath(Path.Combine(path, "appsettings.json"))));

        if (apiPath is null)
        {
            throw new DirectoryNotFoundException("Unable to locate the Scraper.Api project for design-time configuration.");
        }

        return Path.GetFullPath(apiPath);
    }
}
