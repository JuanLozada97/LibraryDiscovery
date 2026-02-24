using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Ports;

public interface IGenerativePlanner
{
    Task<DiscoveryPlan> BuildPlanAsync(string blob, SearchQuery parsed, CancellationToken ct);
}