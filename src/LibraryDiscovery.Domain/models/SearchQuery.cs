namespace LibraryDiscovery.Domain.Models;

public sealed record SearchQuery(
    string RawBlob,
    string Normalized,
    IReadOnlyList<string> Tokens,
    string? Isbn
);