namespace LibraryDiscovery.Domain.Models;

public sealed record AuthorDetails(
    string AuthorId,
    string Name,
    string? Bio
);