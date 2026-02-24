namespace LibraryDiscovery.Domain.Models;

public sealed record DiscoveryResult(
    BookCandidate Candidate,
    double Score,                    
    IReadOnlyList<string> Reasons
);