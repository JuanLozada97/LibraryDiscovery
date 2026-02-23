namespace LibraryDiscovery.Api.Models;

public sealed record DiscoverResponse(
    BookCandidateDto? SingleMatch,
    IReadOnlyList<BookCandidateDto> Candidates,
    bool HasClearWinner,
    QueryInterpretationDto? QueryInterpretation
);

public sealed record BookCandidateDto(
    string WorkId,
    string Title,
    IReadOnlyList<string> Authors,
    int? FirstPublishYear,
    string? CoverUrl,
    string MatchRank,
    string MatchReason
);

public sealed record QueryInterpretationDto(
    string? ExtractedTitle,
    IReadOnlyList<string> ExtractedAuthors,
    IReadOnlyList<string> Keywords
);
