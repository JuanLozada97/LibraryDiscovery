using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Scoring;

public sealed class SimpleBookMatcher : IBookMatcher
{
    public DiscoveryResult Score(SearchQuery query, BookCandidate candidate)
    {
        var reasons = new List<string>();

        var qTokens = query.Tokens.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var titleTokens = Tokenize(candidate.Title);
        var authorTokens = candidate.Authors.SelectMany(Tokenize).ToHashSet(StringComparer.OrdinalIgnoreCase);

        double titleOverlap = OverlapRatio(qTokens, titleTokens);
        double authorOverlap = OverlapRatio(qTokens, authorTokens);

        double score = 0.70 * titleOverlap + 0.30 * authorOverlap;

        if (titleOverlap > 0) reasons.Add($"Title match: {Math.Round(titleOverlap * 100)}% token overlap");
        if (authorOverlap > 0) reasons.Add($"Author match: {Math.Round(authorOverlap * 100)}% token overlap");

        if (!string.IsNullOrWhiteSpace(query.Isbn))
        {
            score = Math.Min(1.0, score + 0.15);
            reasons.Add("ISBN detected in input (boost applied)");
        }

        return new DiscoveryResult(candidate, score, reasons);
    }

    private static HashSet<string> Tokenize(string s)
        => s.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(t => new string(t.Where(char.IsLetterOrDigit).ToArray()))
            .Where(t => t.Length >= 3)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static double OverlapRatio(HashSet<string> a, HashSet<string> b)
    {
        if (a.Count == 0 || b.Count == 0) return 0;
        var intersection = a.Intersect(b).Count();
        var denom = Math.Min(a.Count, b.Count);
        return denom == 0 ? 0 : (double)intersection / denom;
    }
}