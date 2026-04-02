namespace Scraper.Infrastructure.Persistence;

public sealed record PostgresConnectionOptions(string ConnectionString)
{
    public const string ConnectionStringName = "PostgreSql";
}
