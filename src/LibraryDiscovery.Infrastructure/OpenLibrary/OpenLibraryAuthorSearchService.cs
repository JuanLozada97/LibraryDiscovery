using System.Net.Http.Json;
using LibraryDiscovery.Domain;
using LibraryDiscovery.Infrastructure.OpenLibrary;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

public sealed class OpenLibraryAuthorSearchService : IAuthorSearchService
{
    private const string BaseUrl = "https://openlibrary.org";
    private readonly HttpClient _httpClient;

    public OpenLibraryAuthorSearchService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
            _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    public async Task<IReadOnlyList<string>> SearchAuthorKeysAsync(string authorQuery, int limit = 5, CancellationToken cancellationToken = default)
    {
        var url = $"/search/authors.json?q={Uri.EscapeDataString(authorQuery)}&limit={limit}";
        var response = await _httpClient.GetFromJsonAsync<OpenLibraryAuthorsSearchResponse>(url, cancellationToken).ConfigureAwait(false);
        if (response?.Docs == null) return Array.Empty<string>();

        return response.Docs
            .Where(d => !string.IsNullOrEmpty(d.Key))
            .Select(d => d.Key!.TrimStart('/'))
            .ToList();
    }
}
