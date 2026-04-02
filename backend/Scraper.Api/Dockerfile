FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["backend/NuGet.Config", "backend/"]
COPY ["backend/Directory.Build.props", "backend/"]
COPY ["backend/Scraper.Api/Scraper.Api.csproj", "backend/Scraper.Api/"]
COPY ["backend/Scraper.Application/Scraper.Application.csproj", "backend/Scraper.Application/"]
COPY ["backend/Scraper.Domain/Scraper.Domain.csproj", "backend/Scraper.Domain/"]
COPY ["backend/Scraper.Infrastructure/Scraper.Infrastructure.csproj", "backend/Scraper.Infrastructure/"]
COPY ["backend/Scraper.Worker/Scraper.Worker.csproj", "backend/Scraper.Worker/"]

RUN dotnet restore "backend/Scraper.Api/Scraper.Api.csproj" --configfile "backend/NuGet.Config" -m:1

COPY backend/. ./backend/

RUN dotnet publish "backend/Scraper.Api/Scraper.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    -m:1

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Scraper.Api.dll"]
