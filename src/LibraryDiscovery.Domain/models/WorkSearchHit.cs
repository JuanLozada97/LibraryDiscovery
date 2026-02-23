namespace LibraryDiscovery.Domain.Models;

/// <summary>
/// Raw search hit from a book search (e.g. Open Library search.json).
/// Used by Application for ranking; AuthorKeys support primary/contributor resolution via work details.
/// </summary>
public sealed record WorkSearchHit(
    string WorkId,
    string Title,
    IReadOnlyList<string> AuthorNames,
    IReadOnlyList<string> AuthorKeys,
    int? FirstPublishYear,
    string? CoverUrl
);
