using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Domain;

public interface IAuthorWorksService
{
    Task<IReadOnlyList<WorkSearchHit>> GetWorksByAuthorAsync(string authorKey, int limit = 5, CancellationToken cancellationToken = default);
}
