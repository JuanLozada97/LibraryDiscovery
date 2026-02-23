using System.Net.Http.Json;
using LibraryDiscovery.Domain;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Infrastructure.OpenLibrary;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

public sealed class OpenLibraryBookSearchService : IBookSearchService
{
    private const string BaseUrl = "https://openlibrary.org";
    private readonly HttpClient _httpClient;

    public OpenLibraryBookSearchService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
            _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    public async Task<IReadOnlyList<WorkSearchHit>> SearchAsync(ExtractedQuery query, int limit = 20, CancellationToken cancellationToken = default)
    {
        var queryParams = new List<string> { $"limit={limit}" };
        if (!string.IsNullOrWhiteSpace(query.Title))
            queryParams.Add($"title={Uri.EscapeDataString(query.Title)}");
        if (query.Authors.Count > 0)
            queryParams.Add($"author={Uri.EscapeDataString(string.Join(" ", query.Authors))}");
        if (queryParams.Count == 1 && query.Keywords.Count > 0)
            queryParams.Add($"q={Uri.EscapeDataString(string.Join(" ", query.Keywords))}");
        else if (!string.IsNullOrWhiteSpace(query.Normalized) && string.IsNullOrWhiteSpace(query.Title) && query.Authors.Count == 0)
            queryParams.Add($"q={Uri.EscapeDataString(query.RawBlob)}");

        var url = $"/search.json?{string.Join("&", queryParams)}";
        var response = await _httpClient.GetFromJsonAsync<OpenLibrarySearchResponse>(url, cancellationToken).ConfigureAwait(false);
        if (response?.Docs == null) return Array.Empty<WorkSearchHit>();

        return response.Docs
            .Where(d => !string.IsNullOrEmpty(d.Key))
            .Select(d => new WorkSearchHit(
                WorkId: d.Key!,
                Title: d.Title ?? "",
                AuthorNames: d.AuthorName ?? new List<string>(),
                AuthorKeys: d.AuthorKey ?? new List<string>(),
                FirstPublishYear: d.FirstPublishYear,
                CoverUrl: d.CoverI is > 0 ? $"https://covers.openlibrary.org/b/id/{d.CoverI}-M.jpg" : null
            ))
            .ToList();
    }
}
