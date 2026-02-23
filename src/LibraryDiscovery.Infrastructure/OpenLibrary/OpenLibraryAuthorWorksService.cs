using System.Net.Http.Json;
using LibraryDiscovery.Domain;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Infrastructure.OpenLibrary;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

public sealed class OpenLibraryAuthorWorksService : IAuthorWorksService
{
    private const string BaseUrl = "https://openlibrary.org";
    private readonly HttpClient _httpClient;

    public OpenLibraryAuthorWorksService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
            _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    public async Task<IReadOnlyList<WorkSearchHit>> GetWorksByAuthorAsync(string authorKey, int limit = 5, CancellationToken cancellationToken = default)
    {
        var path = authorKey.StartsWith("/authors/", StringComparison.OrdinalIgnoreCase) ? authorKey.TrimEnd('/') : $"/authors/{authorKey.TrimStart('/')}";
        var url = $"{path}/works.json?limit={limit}";
        var response = await _httpClient.GetFromJsonAsync<OpenLibraryAuthorWorksResponse>(url, cancellationToken).ConfigureAwait(false);
        if (response?.Entries == null) return Array.Empty<WorkSearchHit>();

        return response.Entries
            .Where(e => !string.IsNullOrEmpty(e.Key))
            .Select(e => new WorkSearchHit(
                WorkId: e.Key!,
                Title: e.Title ?? e.Name ?? "",
                AuthorNames: new List<string>(),
                AuthorKeys: new List<string>(),
                FirstPublishYear: e.FirstPublishDate,
                CoverUrl: e.Covers?.FirstOrDefault() is { } c && c > 0 ? $"https://covers.openlibrary.org/b/id/{c}-M.jpg" : null
            ))
            .ToList();
    }
}
