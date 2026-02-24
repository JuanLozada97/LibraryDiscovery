using LibraryDiscovery.Domain.Models;

namespace LibraryDiscovery.Application.Scoring;

public interface IBookMatcher
{
    DiscoveryResult Score(SearchQuery query, BookCandidate candidate);
}