using LibraryDiscovery.Domain;
using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Services;

public sealed class LibraryDiscoveryService
{
    public const int MaxCandidates = 5;
    private const int SearchLimit = 20;
    private const int EnrichTopN = 10;

    private readonly ITextExtractor _textExtractor;
    private readonly IBookSearchService _bookSearchService;
    private readonly IWorkDetailsService _workDetailsService;
    private readonly IAuthorWorksService _authorWorksService;
    private readonly IAuthorSearchService _authorSearchService;

    public LibraryDiscoveryService(
        ITextExtractor textExtractor,
        IBookSearchService bookSearchService,
        IWorkDetailsService workDetailsService,
        IAuthorWorksService authorWorksService,
        IAuthorSearchService authorSearchService)
    {
        _textExtractor = textExtractor;
        _bookSearchService = bookSearchService;
        _workDetailsService = workDetailsService;
        _authorWorksService = authorWorksService;
        _authorSearchService = authorSearchService;
    }

    public async Task<DiscoveryResult> DiscoverAsync(string rawBlob, CancellationToken cancellationToken = default)
    {
        var query = _textExtractor.Extract(rawBlob);

        var searchHits = await _bookSearchService.SearchAsync(query, SearchLimit, cancellationToken).ConfigureAwait(false);

        if (searchHits.Count == 0 && query.Authors.Count > 0)
        {
            var authorFallback = await TryAuthorOnlyFallbackAsync(query, cancellationToken).ConfigureAwait(false);
            if (authorFallback.Count > 0)
                return BuildResult(null, authorFallback, hasClearWinner: false, query);
        }

        var toEnrich = searchHits.Take(EnrichTopN).ToList();
        var authorRolesByWork = new Dictionary<string, WorkAuthorRoles?>(StringComparer.OrdinalIgnoreCase);
        foreach (var hit in toEnrich)
        {
            var workId = NormalizeWorkId(hit.WorkId);
            if (string.IsNullOrEmpty(workId)) continue;
            var roles = await _workDetailsService.GetAuthorRolesAsync(workId, cancellationToken).ConfigureAwait(false);
            authorRolesByWork[workId] = roles;
        }

        var candidates = RankAndExplain(searchHits, query, authorRolesByWork);

        if (candidates.Count == 0 && query.Authors.Count > 0)
        {
            var authorFallback = await TryAuthorOnlyFallbackAsync(query, cancellationToken).ConfigureAwait(false);
            if (authorFallback.Count > 0)
                return BuildResult(null, authorFallback, hasClearWinner: false, query);
        }

        var singleMatch = candidates.Count == 1 && candidates[0].MatchRank == MatchRank.ExactTitlePrimaryAuthor
            ? candidates[0]
            : null;
        var hasClearWinner = singleMatch is not null;
        var list = candidates.Take(MaxCandidates).ToList();

        return BuildResult(singleMatch, list, hasClearWinner, query);
    }

    private async Task<IReadOnlyList<BookCandidate>> TryAuthorOnlyFallbackAsync(ExtractedQuery query, CancellationToken cancellationToken)
    {
        var authorQuery = query.Authors.Count > 0 ? string.Join(" ", query.Authors) : query.Normalized;
        var authorKeys = await _authorSearchService.SearchAuthorKeysAsync(authorQuery, limit: 3, cancellationToken).ConfigureAwait(false);
        var all = new List<BookCandidate>();
        foreach (var key in authorKeys.Take(2))
        {
            var works = await _authorWorksService.GetWorksByAuthorAsync(key, limit: 5, cancellationToken).ConfigureAwait(false);
            foreach (var w in works)
            {
                all.Add(new BookCandidate(
                    w.WorkId,
                    w.Title,
                    w.AuthorNames,
                    w.FirstPublishYear,
                    w.CoverUrl,
                    MatchRank.AuthorOnlyFallback,
                    "No strong title match; this is one of the most notable works by this author."
                ));
            }
        }
        return all.DistinctBy(b => b.WorkId).Take(MaxCandidates).ToList();
    }

    private static DiscoveryResult BuildResult(BookCandidate? singleMatch, IReadOnlyList<BookCandidate> candidates, bool hasClearWinner, ExtractedQuery query)
    {
        return new DiscoveryResult(
            SingleMatch: singleMatch,
            Candidates: candidates,
            HasClearWinner: hasClearWinner,
            QueryInterpretation: query
        );
    }

    private List<BookCandidate> RankAndExplain(
        IReadOnlyList<WorkSearchHit> hits,
        ExtractedQuery query,
        IReadOnlyDictionary<string, WorkAuthorRoles?> authorRolesByWork)
    {
        var queryTitleNorm = string.IsNullOrEmpty(query.Title) ? null : BlobTextExtractor.NormalizeForMatching(query.Title);
        var queryAuthorNorms = query.Authors.Select(a => BlobTextExtractor.NormalizeForMatching(a)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var list = new List<BookCandidate>();
        foreach (var hit in hits)
        {
            var workId = NormalizeWorkId(hit.WorkId);
            authorRolesByWork.TryGetValue(workId ?? "", out var roles);

            var titleMatch = ClassifyTitleMatch(queryTitleNorm, hit.Title);
            var (authorMatch, isPrimary) = ClassifyAuthorMatch(hit, queryAuthorNorms, roles);

            MatchRank rank;
            string reason;
            if (titleMatch == TitleMatch.Exact && authorMatch && isPrimary == true)
            {
                rank = MatchRank.ExactTitlePrimaryAuthor;
                reason = "Exact title match and the author is the primary author of this work.";
            }
            else if (titleMatch == TitleMatch.Exact && authorMatch && isPrimary == false)
            {
                rank = MatchRank.ExactTitleContributorOnly;
                reason = "Exact title match; the author appears as a contributor, not the primary author.";
            }
            else if ((titleMatch == TitleMatch.Exact || titleMatch == TitleMatch.Near) && authorMatch)
            {
                rank = MatchRank.NearMatchTitleAuthor;
                reason = "Title is a close match and the author is associated with this work.";
            }
            else if (titleMatch == TitleMatch.Near && !authorMatch && query.Authors.Count == 0)
            {
                rank = MatchRank.NearMatchTitleAuthor;
                reason = "Title is a close match to your search.";
            }
            else if (titleMatch != TitleMatch.None || authorMatch)
            {
                rank = MatchRank.NearMatchTitleAuthor;
                reason = authorMatch ? "Author is associated with this work; title may differ." : "Partial match from search.";
            }
            else
                continue;

            list.Add(new BookCandidate(
                hit.WorkId,
                hit.Title,
                hit.AuthorNames,
                hit.FirstPublishYear,
                hit.CoverUrl,
                rank,
                reason
            ));
        }

        return list
            .OrderBy(c => (int)c.MatchRank)
            .ThenByDescending(c => c.MatchRank == MatchRank.ExactTitlePrimaryAuthor ? 1 : 0)
            .ToList();
    }

    private enum TitleMatch { None, Near, Exact }

    private static TitleMatch ClassifyTitleMatch(string? queryTitleNorm, string workTitle)
    {
        if (string.IsNullOrEmpty(queryTitleNorm)) return TitleMatch.None;
        var workNorm = BlobTextExtractor.NormalizeForMatching(workTitle);
        if (string.Equals(queryTitleNorm, workNorm, StringComparison.OrdinalIgnoreCase)) return TitleMatch.Exact;
        if (workNorm.Contains(queryTitleNorm, StringComparison.OrdinalIgnoreCase) ||
            queryTitleNorm.Contains(workNorm, StringComparison.OrdinalIgnoreCase))
            return TitleMatch.Near;
        if (LevenshteinRatio(queryTitleNorm, workNorm) >= 0.85) return TitleMatch.Near;
        return TitleMatch.None;
    }

    private static (bool authorMatch, bool? isPrimary) ClassifyAuthorMatch(
        WorkSearchHit hit,
        IReadOnlyCollection<string> queryAuthorNorms,
        WorkAuthorRoles? roles)
    {
        if (queryAuthorNorms.Count == 0) return (false, null);
        var matchedPrimary = false;
        var matchedContributor = false;
        for (var i = 0; i < Math.Min(hit.AuthorNames.Count, hit.AuthorKeys.Count); i++)
        {
            var nameNorm = BlobTextExtractor.NormalizeForMatching(hit.AuthorNames[i]);
            var matchesQuery = queryAuthorNorms.Any(q => nameNorm.Contains(q, StringComparison.OrdinalIgnoreCase) || q.Contains(nameNorm, StringComparison.OrdinalIgnoreCase));
            if (!matchesQuery) continue;
            var keyNorm = hit.AuthorKeys[i].TrimStart('/').Replace("authors/", "", StringComparison.OrdinalIgnoreCase);
            var role = roles?.Authors.FirstOrDefault(a => a.AuthorKey.TrimStart('/').Replace("authors/", "", StringComparison.OrdinalIgnoreCase).Equals(keyNorm, StringComparison.OrdinalIgnoreCase));
            if (role is not null && role.IsPrimary) matchedPrimary = true;
            else if (role is not null) matchedContributor = true;
            else matchedPrimary = true;
        }
        var anyMatch = matchedPrimary || matchedContributor;
        if (!anyMatch) return (false, null);
        if (roles is null || roles.Authors.Count == 0) return (true, true);
        return (true, matchedPrimary ? true : false);
    }

    private static double LevenshteinRatio(string a, string b)
    {
        if (a.Length == 0 && b.Length == 0) return 1.0;
        var maxLen = Math.Max(a.Length, b.Length);
        var dist = LevenshteinDistance(a, b);
        return 1.0 - (double)dist / maxLen;
    }

    private static int LevenshteinDistance(string a, string b)
    {
        var n = a.Length;
        var m = b.Length;
        var d = new int[n + 1, m + 1];
        for (var i = 0; i <= n; i++) d[i, 0] = i;
        for (var j = 0; j <= m; j++) d[0, j] = j;
        for (var i = 1; i <= n; i++)
        for (var j = 1; j <= m; j++)
        {
            var cost = a[i - 1] == b[j - 1] ? 0 : 1;
            d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
        }
        return d[n, m];
    }

    private static string? NormalizeWorkId(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        var k = key.TrimStart('/').Replace("works/", "", StringComparison.OrdinalIgnoreCase);
        return string.IsNullOrEmpty(k) ? null : k;
    }
}
