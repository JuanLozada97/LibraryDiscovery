namespace LibraryDiscovery.Infrastructure.OpenLibrary;

public sealed class OpenLibraryOptions
{
    public string BaseUrl { get; init; } = "https://openlibrary.org";
    public string SearchPath { get; init; } = "/search.json";
    public string UserAgent { get; init; } = "LibraryDiscovery (juandlozadat@gmail.com)";

    public string WorkPathTemplate { get; init; } = "/works/{0}.json";
    public string AuthorPathTemplate { get; init; } = "/authors/{0}.json";
    public string AuthorWorksPathTemplate { get; init; } = "/authors/{0}/works.json";
}