using LibraryDiscovery.Application.Ports;
using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Execution;

public sealed class WorkStepExecutor : IStepExecutor
{
    private readonly IBookCatalogClient _catalog;

    public WorkStepExecutor(IBookCatalogClient catalog) => _catalog = catalog;

    public bool CanExecute(DiscoveryAction action) => action is WorkAction;

    public async Task ExecuteAsync(DiscoveryAction action, DiscoveryExecutionContext ctx, CancellationToken ct)
    {
        var a = (WorkAction)action;

        var details = await _catalog.GetWorkAsync(a.WorkId, ct);
        if (details is null) return;

        ctx.Enrichment[$"work:{a.WorkId}"] = details;
    }
}