namespace LibraryDiscovery.Domain;

/// <summary>
/// Resolves author name to Open Library author key(s) for author-only fallback.
/// </summary>
public interface IAuthorSearchService
{
    Task<IReadOnlyList<string>> SearchAuthorKeysAsync(string authorQuery, int limit = 5, CancellationToken cancellationToken = default);
}
