using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Scraper.Application.DTOs;
using Scraper.Application.Interfaces;
using Scraper.Infrastructure.Options;

namespace Scraper.Infrastructure.External;

public class PythonExtractionClient : IPythonExtractionClient
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IOptions<PythonExtractorOptions> _pythonExtractorOptions;

    public PythonExtractionClient(
        IHttpClientFactory httpClientFactory,
        IOptions<PythonExtractorOptions> pythonExtractorOptions)
    {
        _httpClientFactory = httpClientFactory;
        _pythonExtractorOptions = pythonExtractorOptions;
    }

    public async Task<PythonExtractionResponseDto> ExtractLocationsAsync(
        PythonExtractionRequestDto request,
        CancellationToken cancellationToken)
    {
        var options = _pythonExtractorOptions.Value;

        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var baseUri))
        {
            throw new InvalidOperationException(
                $"Python extractor base URL '{options.BaseUrl}' is not a valid absolute URL.");
        }

        var client = _httpClientFactory.CreateClient("PythonExtractor");
        client.BaseAddress = baseUri;
        
        try
        {
            using var response = await client.PostAsJsonAsync("extract/locations", new
            {
                source_url = request.SourceUrl,
                html = request.Html,
                schema_definition = request.SchemaDefinition,
                example_input = request.ExampleInput,
                example_output = request.ExampleOutput,
                prompt_instructions = request.PromptInstructions
            }, SerializerOptions, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var problemBody = await response.Content.ReadAsStringAsync(cancellationToken);
                var safeBody = problemBody.Length <= 500
                    ? problemBody
                    : problemBody[..500];

                throw new HttpRequestException(
                    $"Python extractor returned status code {(int)response.StatusCode} ({response.ReasonPhrase}). Body: {safeBody}");
            }

            var payload = await response.Content.ReadFromJsonAsync<PythonExtractorResponsePayload>(
                SerializerOptions,
                cancellationToken);

            if (payload is null)
            {
                throw new InvalidOperationException("Python extractor returned an empty response body.");
            }

            var locations = payload.locations
                .Select(location => new PythonExtractedLocationDto(
                    location.name,
                    location.street,
                    location.city,
                    location.region,
                    location.postal_code,
                    location.country,
                    location.phone,
                    location.hours,
                    location.latitude,
                    location.longitude,
                    location.external_id,
                    location.raw_fragment))
                .ToList();

            return new PythonExtractionResponseDto(
                payload.source_url ?? request.SourceUrl,
                payload.location_count,
                locations,
                payload.used_fallback,
                payload.extraction_mode ?? "unknown",
                new PythonExtractionDiagnosticsDto(
                    payload.diagnostics?.cleaned_text_length ?? 0,
                    payload.diagnostics?.html_length ?? request.Html.Length,
                    payload.diagnostics?.chunk_count ?? 0,
                    payload.diagnostics?.provider_used ?? "unknown",
                    payload.diagnostics?.warning_messages?.ToArray() ?? Array.Empty<string>()));
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                $"Python extractor timed out after {Math.Max(1, options.TimeoutSeconds)} seconds.",
                exception);
        }
    }

    public async Task<PythonCompanySyncResponseDto> SyncCompanyLocationsAsync(
        PythonCompanySyncRequestDto request,
        CancellationToken cancellationToken)
    {
        var options = _pythonExtractorOptions.Value;

        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var baseUri))
        {
            throw new InvalidOperationException(
                $"Python extractor base URL '{options.BaseUrl}' is not a valid absolute URL.");
        }

        var client = _httpClientFactory.CreateClient("PythonExtractor");
        client.BaseAddress = baseUri;

        try
        {
            using var response = await client.PostAsJsonAsync("sync/company-locations", new
            {
                company_id = request.CompanyId,
                company_name = request.CompanyName,
                slug = request.Slug,
                website = request.Website,
                adapter_key = request.AdapterKey,
                source_url = request.SourceUrl
            }, SerializerOptions, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var problemBody = await response.Content.ReadAsStringAsync(cancellationToken);
                var safeBody = problemBody.Length <= 500
                    ? problemBody
                    : problemBody[..500];

                throw new HttpRequestException(
                    $"Python company sync returned status code {(int)response.StatusCode} ({response.ReasonPhrase}). Body: {safeBody}");
            }

            var payload = await response.Content.ReadFromJsonAsync<PythonCompanySyncResponsePayload>(
                SerializerOptions,
                cancellationToken);

            if (payload is null)
            {
                throw new InvalidOperationException("Python company sync returned an empty response body.");
            }

            var locations = payload.locations
                .Select(location => new PythonCompanyLocationDto(
                    location.external_id,
                    location.location_name,
                    location.street,
                    location.city,
                    location.region,
                    location.postal_code,
                    location.country,
                    location.phone,
                    location.hours,
                    location.latitude,
                    location.longitude,
                    location.raw_fragment))
                .ToList();

            return new PythonCompanySyncResponseDto(
                payload.source_url ?? request.SourceUrl,
                payload.adapter_key ?? request.AdapterKey,
                payload.location_count,
                locations,
                payload.used_fallback,
                payload.sync_mode ?? "unknown",
                new PythonCompanySyncDiagnosticsDto(
                    payload.diagnostics?.provider_used ?? "unknown",
                    payload.diagnostics?.used_browser ?? false,
                    payload.diagnostics?.candidate_count ?? payload.location_count,
                    payload.diagnostics?.warning_messages?.ToArray() ?? Array.Empty<string>()));
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                $"Python company sync timed out after {Math.Max(1, options.TimeoutSeconds)} seconds.",
                exception);
        }
    }

    private sealed class PythonExtractorResponsePayload
    {
        public string? source_url { get; set; }

        public int location_count { get; set; }

        public List<PythonExtractorLocationPayload> locations { get; set; } = new();

        public bool used_fallback { get; set; }

        public string? extraction_mode { get; set; }

        public PythonExtractorDiagnosticsPayload? diagnostics { get; set; }
    }

    private sealed class PythonExtractorLocationPayload
    {
        public string? name { get; set; }
        public string? street { get; set; }
        public string? city { get; set; }
        public string? region { get; set; }
        public string? postal_code { get; set; }
        public string? country { get; set; }
        public string? phone { get; set; }
        public string? hours { get; set; }
        public double? latitude { get; set; }
        public double? longitude { get; set; }
        public string? external_id { get; set; }
        public string? raw_fragment { get; set; }
    }

    private sealed class PythonExtractorDiagnosticsPayload
    {
        public int cleaned_text_length { get; set; }
        public int html_length { get; set; }
        public int chunk_count { get; set; }
        public string? provider_used { get; set; }
        public List<string> warning_messages { get; set; } = new();
    }

    private sealed class PythonCompanySyncResponsePayload
    {
        public string? source_url { get; set; }
        public string? adapter_key { get; set; }
        public int location_count { get; set; }
        public List<PythonCompanySyncLocationPayload> locations { get; set; } = new();
        public bool used_fallback { get; set; }
        public string? sync_mode { get; set; }
        public PythonCompanySyncDiagnosticsPayload? diagnostics { get; set; }
    }

    private sealed class PythonCompanySyncLocationPayload
    {
        public string? external_id { get; set; }
        public string? location_name { get; set; }
        public string? street { get; set; }
        public string? city { get; set; }
        public string? region { get; set; }
        public string? postal_code { get; set; }
        public string? country { get; set; }
        public string? phone { get; set; }
        public string? hours { get; set; }
        public double? latitude { get; set; }
        public double? longitude { get; set; }
        public string? raw_fragment { get; set; }
    }

    private sealed class PythonCompanySyncDiagnosticsPayload
    {
        public string? provider_used { get; set; }
        public bool used_browser { get; set; }
        public int candidate_count { get; set; }
        public List<string> warning_messages { get; set; } = new();
    }
}
