FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["backend/NuGet.Config", "backend/"]
COPY ["backend/Directory.Build.props", "backend/"]
COPY ["backend/Scraper.Worker/Scraper.Worker.csproj", "backend/Scraper.Worker/"]
COPY ["backend/Scraper.Application/Scraper.Application.csproj", "backend/Scraper.Application/"]
COPY ["backend/Scraper.Domain/Scraper.Domain.csproj", "backend/Scraper.Domain/"]
COPY ["backend/Scraper.Infrastructure/Scraper.Infrastructure.csproj", "backend/Scraper.Infrastructure/"]
COPY ["backend/Scraper.Api/Scraper.Api.csproj", "backend/Scraper.Api/"]

RUN dotnet restore "backend/Scraper.Worker/Scraper.Worker.csproj" --configfile "backend/NuGet.Config" -m:1

COPY backend/. ./backend/

RUN dotnet publish "backend/Scraper.Worker/Scraper.Worker.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    -m:1

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Scraper.Worker.dll"]
