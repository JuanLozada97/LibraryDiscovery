namespace LibraryDiscovery.Domain.Models;

public enum MatchRank
{
    ExactTitlePrimaryAuthor,
    ExactTitleContributorOnly,
    NearMatchTitleAuthor,
    AuthorOnlyFallback
}
