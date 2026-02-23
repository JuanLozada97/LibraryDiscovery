using LibraryDiscovery.Application.Services;
using LibraryDiscovery.Domain;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Tests.Fakes;
using Xunit;

namespace LibraryDiscovery.Tests;

public class LibraryDiscoveryServiceTests
{
    [Fact]
    public async Task DiscoverAsync_EmptyBlob_ReturnsEmptyCandidates()
    {
        var service = CreateService(
            searchHits: Array.Empty<WorkSearchHit>(),
            authorRoles: null,
            authorWorks: Array.Empty<WorkSearchHit>(),
            authorKeys: Array.Empty<string>());

        var result = await service.DiscoverAsync("  ");

        Assert.Empty(result.Candidates);
        Assert.Null(result.SingleMatch);
        Assert.False(result.HasClearWinner);
    }

    [Fact]
    public async Task DiscoverAsync_OneExactTitlePrimaryAuthor_ReturnsSingleMatch()
    {
        var hit = new WorkSearchHit("/works/OL27448W", "The Lord of the Rings",
            new[] { "J.R.R. Tolkien" }, new[] { "OL26320A" }, 1954,
            "https://covers.openlibrary.org/b/id/1-M.jpg");
        var roles = new WorkAuthorRoles("OL27448W", new[] { new AuthorRole("OL26320A", true) });
        var service = CreateService(
            searchHits: new[] { hit },
            authorRoles: new Dictionary<string, WorkAuthorRoles?> { ["OL27448W"] = roles },
            authorWorks: Array.Empty<WorkSearchHit>(),
            authorKeys: Array.Empty<string>());

        var result = await service.DiscoverAsync("The Lord of the Rings by J.R.R. Tolkien");

        Assert.True(result.HasClearWinner);
        Assert.NotNull(result.SingleMatch);
        Assert.Equal(MatchRank.ExactTitlePrimaryAuthor, result.SingleMatch.MatchRank);
        Assert.Single(result.Candidates);
        Assert.Contains("primary author", result.SingleMatch.MatchReason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DiscoverAsync_NoSearchResultsButAuthor_ReturnsAuthorOnlyFallback()
    {
        var authorWork = new WorkSearchHit("/works/OL27448W", "The Lord of the Rings",
            new List<string>(), new List<string>(), 1954, null);
        var service = CreateService(
            searchHits: Array.Empty<WorkSearchHit>(),
            authorRoles: null,
            authorWorks: new[] { authorWork },
            authorKeys: new[] { "OL26320A" });

        var result = await service.DiscoverAsync("J.R.R. Tolkien");

        Assert.False(result.HasClearWinner);
        Assert.NotEmpty(result.Candidates);
        Assert.All(result.Candidates, c => Assert.Equal(MatchRank.AuthorOnlyFallback, c.MatchRank));
        Assert.True(result.Candidates.Count <= LibraryDiscoveryService.MaxCandidates);
    }

    private static LibraryDiscoveryService CreateService(
        IReadOnlyList<WorkSearchHit> searchHits,
        IReadOnlyDictionary<string, WorkAuthorRoles?>? authorRoles,
        IReadOnlyList<WorkSearchHit> authorWorks,
        IReadOnlyList<string> authorKeys)
    {
        var extractor = new BlobTextExtractor();
        var search = new FakeBookSearchService(searchHits);
        var workDetails = new FakeWorkDetailsService(authorRoles ?? new Dictionary<string, WorkAuthorRoles?>());
        var authorWorksSvc = new FakeAuthorWorksService(authorWorks);
        var authorSearch = new FakeAuthorSearchService(authorKeys);
        return new LibraryDiscoveryService(extractor, search, workDetails, authorWorksSvc, authorSearch);
    }
}
