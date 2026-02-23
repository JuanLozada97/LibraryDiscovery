using LibraryDiscovery.Domain;
using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Tests.Fakes;

internal sealed class FakeBookSearchService(IReadOnlyList<WorkSearchHit> hits) : IBookSearchService
{
    public Task<IReadOnlyList<WorkSearchHit>> SearchAsync(ExtractedQuery query, int limit = 20, CancellationToken cancellationToken = default)
        => Task.FromResult(hits);
}

internal sealed class FakeWorkDetailsService(IReadOnlyDictionary<string, WorkAuthorRoles?> roles) : IWorkDetailsService
{
    public Task<WorkAuthorRoles?> GetAuthorRolesAsync(string workId, CancellationToken cancellationToken = default)
    {
        var key = workId.TrimStart('/').Replace("works/", "", StringComparison.OrdinalIgnoreCase);
        return Task.FromResult(roles.TryGetValue(key, out var r) ? r : null);
    }
}

internal sealed class FakeAuthorWorksService(IReadOnlyList<WorkSearchHit> works) : IAuthorWorksService
{
    public Task<IReadOnlyList<WorkSearchHit>> GetWorksByAuthorAsync(string authorKey, int limit = 5, CancellationToken cancellationToken = default)
        => Task.FromResult(works.Take(limit).ToList());
}

internal sealed class FakeAuthorSearchService(IReadOnlyList<string> keys) : IAuthorSearchService
{
    public Task<IReadOnlyList<string>> SearchAuthorKeysAsync(string authorQuery, int limit = 5, CancellationToken cancellationToken = default)
        => Task.FromResult(keys.Take(limit).ToList());
}
