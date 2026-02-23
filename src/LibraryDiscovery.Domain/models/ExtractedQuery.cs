namespace LibraryDiscovery.Domain.Models;

public sealed record ExtractedQuery(
    string RawBlob,
    string Normalized,
    string? Title,
    IReadOnlyList<string> Authors,
    IReadOnlyList<string> Keywords,
    string? Isbn
);
