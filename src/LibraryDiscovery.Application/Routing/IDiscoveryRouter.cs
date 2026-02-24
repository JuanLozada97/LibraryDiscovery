using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Routing;

public interface IDiscoveryRouter
{
    Task<DiscoveryPlan> BuildPlanAsync(string blob, SearchQuery parsed, CancellationToken ct);
}