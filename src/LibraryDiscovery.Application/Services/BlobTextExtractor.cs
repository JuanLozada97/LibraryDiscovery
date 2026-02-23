using System.Text.RegularExpressions;
using LibraryDiscovery.Domain;
using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Services;

public sealed class BlobTextExtractor : ITextExtractor
{
    private static readonly Regex Isbn10Regex = new(@"\b(?:97[89])?\d{9}[\dXx]\b", RegexOptions.Compiled);
    private static readonly Regex Isbn13Regex = new(@"\b97[89]\d{10}\b", RegexOptions.Compiled);

    private static readonly string[] ByPrefixes = { " by ", " BY ", " By " };
    private static readonly string[] AuthorPrefixes = { "author:", "author：", "authors:", "writer:" };

    public ExtractedQuery Extract(string rawBlob)
    {
        if (string.IsNullOrWhiteSpace(rawBlob))
            return new ExtractedQuery(rawBlob ?? "", "", null, Array.Empty<string>(), Array.Empty<string>(), null);

        var normalized = NormalizeForMatching(rawBlob);
        var isbn = ExtractIsbn(rawBlob);
        var (title, authors, keywords) = ParseTitleAuthorAndKeywords(rawBlob, isbn);

        return new ExtractedQuery(
            RawBlob: rawBlob.Trim(),
            Normalized: normalized,
            Title: string.IsNullOrWhiteSpace(title) ? null : title.Trim(),
            Authors: authors.Count > 0 ? authors : Array.Empty<string>(),
            Keywords: keywords.Count > 0 ? keywords : Array.Empty<string>(),
            Isbn: isbn
        );
    }

    internal static string NormalizeForMatching(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var t = text.ToLowerInvariant();
        t = Regex.Replace(t, @"[\s\p{P}]+", " ");
        t = t.Trim();
        return Regex.Replace(t, @"\s+", " ");
    }

    private static string? ExtractIsbn(string raw)
    {
        var m = Isbn13Regex.Match(raw);
        if (m.Success) return m.Value;
        m = Isbn10Regex.Match(raw);
        return m.Success ? m.Value : null;
    }

    private static (string? title, IReadOnlyList<string> authors, IReadOnlyList<string> keywords) ParseTitleAuthorAndKeywords(string raw, string? isbn)
    {
        var working = raw;
        if (!string.IsNullOrEmpty(isbn))
            working = Regex.Replace(working, Regex.Escape(isbn), " ", RegexOptions.IgnoreCase);

        string? title = null;
        var authors = new List<string>();

        foreach (var prefix in ByPrefixes)
        {
            var idx = working.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                title = working[..idx].Trim();
                var after = working[(idx + prefix.Length)..].Trim();
                authors = SplitAuthors(after);
                break;
            }
        }

        if (title is null)
        {
            foreach (var prefix in AuthorPrefixes)
            {
                var idx = working.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    var before = working[..idx].Trim();
                    var after = working[(idx + prefix.Length)..].Trim();
                    title = before.Length > 0 ? before : null;
                    authors = SplitAuthors(after);
                    break;
                }
            }
        }

        if (title is null && authors.Count == 0)
        {
            var lastComma = working.LastIndexOf(',');
            if (lastComma > 0 && lastComma < working.Length - 1)
            {
                title = working[..lastComma].Trim();
                authors = SplitAuthors(working[(lastComma + 1)..]);
            }
        }

        if (title is null)
            title = working.Trim();

        var keywordList = new List<string>();
        if (!string.IsNullOrWhiteSpace(title))
            keywordList.AddRange(Tokenize(title));
        foreach (var a in authors)
            keywordList.AddRange(Tokenize(a));
        keywordList = keywordList.Distinct(StringComparer.OrdinalIgnoreCase).Where(w => w.Length > 1).ToList();

        return (title, authors, keywordList);
    }

    private static List<string> SplitAuthors(string segment)
    {
        return segment
            .Split(new[] { ',', ';', '&' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .SelectMany(s => s.Split(" and ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .ToList();
    }

    private static List<string> Tokenize(string text)
    {
        return Regex.Split(NormalizeForMatching(text), @"\s+")
            .Where(w => w.Length > 0)
            .ToList();
    }
}
