namespace LibraryDiscovery.Api.Contracts;

public sealed class DiscoveryResponse
{
    public List<CandidateDto> Candidates { get; set; } = new();
}

public sealed class CandidateDto
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";              // primary author
    public int? FirstPublishYear { get; set; }

    public OpenLibraryRefDto OpenLibrary { get; set; } = new();
    public string? CoverUrl { get; set; }

    public string Explanation { get; set; } = "";         // one sentence
}

public sealed class OpenLibraryRefDto
{
    public string WorkId { get; set; } = "";              // OLxxxxW
    public string WorkUrl { get; set; } = "";             // https://openlibrary.org/works/OLxxxxW
}