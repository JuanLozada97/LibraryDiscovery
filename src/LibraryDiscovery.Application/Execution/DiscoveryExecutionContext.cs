using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Execution;

public sealed class DiscoveryExecutionContext
{
    public string Blob { get; }
    public SearchQuery Parsed { get; }

    public List<BookCandidate> Candidates { get; } = new();
    public Dictionary<string, object> Enrichment { get; } = new(); // simple: luego tipas WorkDetails/AuthorDetails

    public DiscoveryExecutionContext(string blob, SearchQuery parsed)
    {
        Blob = blob;
        Parsed = parsed;
    }
}