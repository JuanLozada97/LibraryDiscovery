using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Domain;

public interface IWorkDetailsService
{
    Task<WorkAuthorRoles?> GetAuthorRolesAsync(string workId, CancellationToken cancellationToken = default);
}
