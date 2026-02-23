namespace LibraryDiscovery.Domain.Models;

/// <summary>
/// Author keys and their role (primary vs contributor) for a work.
/// </summary>
public sealed record WorkAuthorRoles(
    string WorkId,
    IReadOnlyList<AuthorRole> Authors
);

public sealed record AuthorRole(string AuthorKey, bool IsPrimary);
