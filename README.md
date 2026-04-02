# Scraper Platform

This monorepo contains the backend modular monolith and the Python extraction service used for AI-assisted location extraction.

## Structure

- `backend/` - ASP.NET Core 8 API, EF Core persistence, and worker
- `python-extractor/` - FastAPI extraction service with fallback behavior

## Prerequisites

- .NET 8 SDK
- Docker Desktop running for the Docker Compose workflow

## Docker Compose

The backend development stack can be started with one command from the repo root:

```powershell
docker compose up --build
```

This starts:
- PostgreSQL on `localhost:5433`
- API on `http://localhost:5164`
- Swagger on `http://localhost:5164/swagger`
- Python extractor on `http://localhost:8000/health`
- Worker in the background with no published port

To stop the stack:

```powershell
docker compose down
```

To reset the database volume:

```powershell
docker compose down -v
```

### Apply migrations against Docker Postgres

Start the stack first, then run migrations from the host:

```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:ConnectionStrings__PostgreSql="Host=localhost;Port=5433;Database=scraperdb;Username=postgres;Password=postgres"
dotnet ef database update --project .\backend\Scraper.Infrastructure --startup-project .\backend\Scraper.Api -- --environment Development
Remove-Item Env:\ConnectionStrings__PostgreSql
Remove-Item Env:\ASPNETCORE_ENVIRONMENT
```

### Docker verification flow

1. Run `docker compose up --build`.
2. Run the EF migration command from the host.
3. Check API health at `http://localhost:5164/health`.
4. Open Swagger at `http://localhost:5164/swagger`.
5. Check Python extractor health at `http://localhost:8000/health`.
6. Create a source and job in Swagger.
7. Watch worker logs with `docker compose logs -f worker`.
8. Verify jobs and results in Swagger or DBeaver using the Docker Postgres connection on `localhost:5433`.

For a guaranteed Docker-local fetch target, create a source with:

```text
http://api:8080/health
```

That URL is reachable from the worker container over the Compose network.

## Run the Python extractor locally

```powershell
cd python-extractor
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
Copy-Item .env.example .env
uvicorn main:app --reload
```

## Run the backend API

```powershell
dotnet build .\backend\Scraper.sln --configfile .\backend\NuGet.Config -m:1
dotnet run --project .\backend\Scraper.Api
```

## Run the worker

```powershell
dotnet run --project .\backend\Scraper.Worker
```

## Database

```powershell
dotnet ef database update --project .\backend\Scraper.Infrastructure --startup-project .\backend\Scraper.Api
```

For DBeaver, use:

- Host: `localhost`
- Port: `5433` for Docker Postgres
- Database: `scraperdb`
- Username: `postgres`
- Password: `postgres`

## Local AI extraction flow without Docker

1. Start PostgreSQL.
2. Start the Python extractor on `http://localhost:8000`.
3. Start the API.
4. Start the worker.
5. Create or use an `Ai` or `Hybrid` source in Swagger.
6. Create a scrape job.
7. Watch the worker logs for fetch, extraction, and persistence messages.
