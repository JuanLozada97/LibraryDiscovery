using System.Text.RegularExpressions;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Domain.Plans;

namespace LibraryDiscovery.Application.Routing;

public sealed class HeuristicDiscoveryRouter : IDiscoveryRouter
{
    private static readonly Regex WorkId = new(@"OL\d+W", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex AuthorId = new(@"OL\d+A", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public Task<DiscoveryPlan> BuildPlanAsync(string blob, SearchQuery parsed, CancellationToken ct)
    {
        blob ??= string.Empty;

        var actions = new List<DiscoveryAction>();

        var q = !string.IsNullOrWhiteSpace(parsed.Isbn)
            ? parsed.Isbn!
            : string.Join(' ', parsed.Tokens.Take(12));

        if (!string.IsNullOrWhiteSpace(q))
            actions.Add(new SearchAction(Query: q, Limit: 50));

        var wid = WorkId.Match(blob).Value;
        if (!string.IsNullOrWhiteSpace(wid))
            actions.Add(new WorkAction(wid.ToUpperInvariant()));

        var aid = AuthorId.Match(blob).Value;
        if (!string.IsNullOrWhiteSpace(aid))
        {
            actions.Add(new AuthorAction(aid.ToUpperInvariant(), Mode: "details", Limit: 20));
        }

        if (actions.Count == 0)
            actions.Add(new SearchAction(Query: parsed.Normalized, Limit: 50));

        var plan = new DiscoveryPlan(
            Intent: "discover_book",
            Actions: actions,
            Explanation: "Heuristic plan: search first; if IDs present, enrich work/author."
        );

        return Task.FromResult(plan);
    }
}