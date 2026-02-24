using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Discovery;

public interface IBookDiscoveryService
{
    Task<(SearchQuery Query, IReadOnlyList<DiscoveryResult> Results)> DiscoverAsync(
        string blob,
        CancellationToken ct);
}