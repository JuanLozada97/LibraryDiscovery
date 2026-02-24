using LibraryDiscovery.Application.Ports;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Execution;

public sealed class SearchStepExecutor : IStepExecutor
{
    private readonly IBookCatalogClient _catalog;

    public SearchStepExecutor(IBookCatalogClient catalog) => _catalog = catalog;

    public bool CanExecute(DiscoveryAction action) => action is SearchAction;

    public async Task ExecuteAsync(DiscoveryAction action, DiscoveryExecutionContext ctx, CancellationToken ct)
    {
        var a = (SearchAction)action;

        var q = new SearchQuery(
            RawBlob: ctx.Blob,
            Normalized: a.Query,
            Tokens: ctx.Parsed.Tokens,
            Isbn: ctx.Parsed.Isbn
        );

        var results = await _catalog.SearchAsync(q, a.Limit, ct);

        ctx.Candidates.Clear();
        ctx.Candidates.AddRange(results);
    }
}