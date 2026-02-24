namespace LibraryDiscovery.Domain.Models;

public sealed record BookCandidate(
    string WorkId,                   
    string Title,
    IReadOnlyList<string> Authors,
    int? FirstPublishYear,
    string? CoverUrl,                 
    string Source                     
);