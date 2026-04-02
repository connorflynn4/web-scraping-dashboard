using System.Net.Http.Headers;
using Scraper.Application.Interfaces;

namespace Scraper.Infrastructure.External;

public class HttpClientPageFetcher : IPageFetcher
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HttpClientPageFetcher(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<string> FetchAsync(string url, CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            throw new InvalidOperationException($"The source URL '{url}' is not a valid absolute URL.");
        }

        var client = _httpClientFactory.CreateClient("PageFetcher");
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("ScraperPlatformWorker", "1.0"));

        try
        {
            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Fetching '{uri}' failed with status code {(int)response.StatusCode} ({response.ReasonPhrase}).");
            }

            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                $"Fetching '{uri}' timed out after {client.Timeout.TotalSeconds} seconds.",
                exception);
        }
    }
}
