namespace LibraryDiscovery.Domain.Models;

public sealed record DiscoveryResult(
    BookCandidate? SingleMatch,
    IReadOnlyList<BookCandidate> Candidates,
    bool HasClearWinner,
    ExtractedQuery? QueryInterpretation
);
