using LibraryDiscovery.Application.Execution;
using LibraryDiscovery.Application.Routing;
using LibraryDiscovery.Application.Scoring;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Domain.Plans;
using Microsoft.Extensions.Options;

namespace LibraryDiscovery.Application.Discovery;

public sealed class BookDiscoveryService : IBookDiscoveryService
{
    private readonly IBlobParser _parser;
    private readonly IDiscoveryRouter _router;
    private readonly IEnumerable<IStepExecutor> _executors;
    private readonly IBookMatcher _matcher;
    private readonly DiscoveryOptions _options;

    public BookDiscoveryService(
        IBlobParser parser,
        IDiscoveryRouter router,
        IEnumerable<IStepExecutor> executors,
        IBookMatcher matcher,
        IOptions<DiscoveryOptions> options)
    {
        _parser = parser;
        _router = router;
        _executors = executors;
        _matcher = matcher;
        _options = options.Value;
    }

    public async Task<(SearchQuery Query, IReadOnlyList<DiscoveryResult> Results)> DiscoverAsync(
        string blob,
        CancellationToken ct)
    {
        var parsed = _parser.Parse(blob);

        var plan = await _router.BuildPlanAsync(blob, parsed, ct);

        var safeActions = ApplyGuardrails(plan.Actions);

        var ctx = new DiscoveryExecutionContext(blob, parsed);

        foreach (var action in safeActions)
        {
            var executor = _executors.FirstOrDefault(e => e.CanExecute(action));
            if (executor is null) continue;
            await executor.ExecuteAsync(action, ctx, ct);
        }

        var scored = ctx.Candidates
            .Select(c => _matcher.Score(parsed, c))
            .OrderByDescending(r => r.Score)
            .Take(_options.MaxResults)
            .ToList();

        return (parsed, scored);
    }

    private IReadOnlyList<DiscoveryAction> ApplyGuardrails(IReadOnlyList<DiscoveryAction> actions)
    {
        var trimmed = actions.Take(_options.MaxSteps).ToList();

        int workCount = 0, authorCount = 0;
        var safe = new List<DiscoveryAction>(trimmed.Count);

        foreach (var a in trimmed)
        {
            if (a is WorkAction)
            {
                if (++workCount > _options.MaxWorkFetches) continue;
            }
            else if (a is AuthorAction)
            {
                if (++authorCount > _options.MaxAuthorFetches) continue;
            }
            safe.Add(a);
        }

        return safe;
    }
}

public sealed class DiscoveryOptions
{
    public int MaxResults { get; init; } = 10;

    public int MaxSteps { get; init; } = 6;
    public int MaxWorkFetches { get; init; } = 3;
    public int MaxAuthorFetches { get; init; } = 2;
}