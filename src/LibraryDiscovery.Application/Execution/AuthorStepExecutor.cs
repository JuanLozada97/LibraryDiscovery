using LibraryDiscovery.Application.Ports;
using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Execution;

public sealed class AuthorStepExecutor : IStepExecutor
{
    private readonly IBookCatalogClient _catalog;

    public AuthorStepExecutor(IBookCatalogClient catalog) => _catalog = catalog;

    public bool CanExecute(DiscoveryAction action) => action is AuthorAction;

    public async Task ExecuteAsync(DiscoveryAction action, DiscoveryExecutionContext ctx, CancellationToken ct)
    {
        var a = (AuthorAction)action;

        if (a.Mode.Equals("works", StringComparison.OrdinalIgnoreCase))
        {
            var works = await _catalog.GetAuthorWorksAsync(a.AuthorId, a.Limit, offset: 0, ct);
            ctx.Enrichment[$"author:{a.AuthorId}:works"] = works;
            return;
        }

        var author = await _catalog.GetAuthorAsync(a.AuthorId, ct);
        if (author is null) return;

        ctx.Enrichment[$"author:{a.AuthorId}:details"] = author;
    }
}