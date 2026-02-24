using System.Text.RegularExpressions;
using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Discovery;

public sealed class SimpleBlobParser : IBlobParser
{
    // ISBN-10 / ISBN-13 tolerante (acepta guiones/espacios)
    private static readonly Regex IsbnRegex = new(
        @"(?<!\d)(97[89][-\s]?)?\d{1,5}[-\s]?\d{1,7}[-\s]?\d{1,7}[-\s]?[\dX](?!\d)",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex TokenSplitRegex = new(
        @"[^a-z0-9]+",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // stopwords mínimas (puedes moverlas luego a config)
    private static readonly HashSet<string> Stop = new(StringComparer.OrdinalIgnoreCase)
    {
        "the","a","an","and","or","of","to","in","for","with",
        "el","la","los","las","un","una","unos","unas","y","o","de","del","para","con","en"
    };

    public SearchQuery Parse(string blob)
    {
        blob ??= string.Empty;

        var normalized = Normalize(blob);
        var isbn = ExtractIsbn(normalized);

        var tokens = Tokenize(normalized)
            .Where(t => t.Length >= 3)
            .Where(t => !Stop.Contains(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new SearchQuery(
            RawBlob: blob,
            Normalized: normalized,
            Tokens: tokens,
            Isbn: isbn
        );
    }

    private static string Normalize(string input)
        => input.Trim().ToLowerInvariant();

    private static string? ExtractIsbn(string normalized)
    {
        var m = IsbnRegex.Match(normalized);
        if (!m.Success) return null;

        var raw = m.Value.Replace("-", "").Replace(" ", "");
        return raw.Length is 10 or 13 ? raw : null;
    }

    private static IEnumerable<string> Tokenize(string normalized)
    {
        return TokenSplitRegex.Split(normalized)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t));
    }
}