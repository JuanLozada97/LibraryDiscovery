using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Ports;

public interface IBookCatalogClient
{
    Task<IReadOnlyList<BookCandidate>> SearchAsync(SearchQuery query, int limit, CancellationToken ct);

    Task<WorkDetails?> GetWorkAsync(string workId, CancellationToken ct);
    Task<AuthorDetails?> GetAuthorAsync(string authorId, CancellationToken ct);
    Task<IReadOnlyList<BookCandidate>> GetAuthorWorksAsync(string authorId, int limit, int offset, CancellationToken ct);
}