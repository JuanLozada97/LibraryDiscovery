using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Domain;

public interface IBookSearchService
{
    Task<IReadOnlyList<WorkSearchHit>> SearchAsync(ExtractedQuery query, int limit = 20, CancellationToken cancellationToken = default);
}
