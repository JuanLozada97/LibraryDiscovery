using LibraryDiscovery.Application.Ports;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Routing;

public sealed class GeminiDiscoveryRouter : IDiscoveryRouter
{
    private readonly IGenerativePlanner _planner;

    public GeminiDiscoveryRouter(IGenerativePlanner planner) => _planner = planner;

    public Task<DiscoveryPlan> BuildPlanAsync(string blob, SearchQuery parsed, CancellationToken ct)
        => _planner.BuildPlanAsync(blob, parsed, ct);
}