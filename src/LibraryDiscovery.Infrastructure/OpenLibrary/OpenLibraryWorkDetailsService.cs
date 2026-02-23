using System.Net.Http.Json;
using LibraryDiscovery.Domain;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Infrastructure.OpenLibrary;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

public sealed class OpenLibraryWorkDetailsService : IWorkDetailsService
{
    private const string BaseUrl = "https://openlibrary.org";
    private readonly HttpClient _httpClient;

    public OpenLibraryWorkDetailsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (_httpClient.BaseAddress == null)
            _httpClient.BaseAddress = new Uri(BaseUrl);
    }

    public async Task<WorkAuthorRoles?> GetAuthorRolesAsync(string workId, CancellationToken cancellationToken = default)
    {
        var path = workId.StartsWith("/works/", StringComparison.OrdinalIgnoreCase) ? workId : $"/works/{workId}";
        var url = $"{path.TrimEnd('/')}.json";
        var response = await _httpClient.GetFromJsonAsync<OpenLibraryWorkResponse>(url, cancellationToken).ConfigureAwait(false);
        if (response?.Authors == null || response.Key == null) return null;

        var workKey = response.Key.TrimStart('/');
        var authors = new List<AuthorRole>();
        foreach (var a in response.Authors)
        {
            var key = a.Author?.Key?.TrimStart('/');
            if (string.IsNullOrEmpty(key)) continue;
            var typeKey = a.Type?.Key ?? "";
            var isPrimary = typeKey.Contains("author_role", StringComparison.OrdinalIgnoreCase) || typeKey.EndsWith("/type/author_role", StringComparison.OrdinalIgnoreCase);
            authors.Add(new AuthorRole(key, isPrimary));
        }
        return new WorkAuthorRoles(workKey, authors);
    }
}
