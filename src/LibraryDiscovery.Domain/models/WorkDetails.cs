namespace LibraryDiscovery.Domain.Models;

public sealed record WorkDetails(
    string WorkId,
    string? Description,
    IReadOnlyList<string> Subjects
);