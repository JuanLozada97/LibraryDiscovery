namespace LibraryDiscovery.Domain.Plans;

public sealed record DiscoveryPlan(
    string Intent,
    IReadOnlyList<DiscoveryAction> Actions,
    string? Explanation
);

public abstract record DiscoveryAction(string Type);

public sealed record SearchAction(string Query, int Limit = 50)
    : DiscoveryAction("search");

public sealed record WorkAction(string WorkId)
    : DiscoveryAction("work");

public sealed record AuthorAction(string AuthorId, string Mode = "details", int Limit = 20)
    : DiscoveryAction("author");