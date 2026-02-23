using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

internal sealed class OpenLibraryAuthorWorksResponse
{
    [JsonPropertyName("entries")]
    public List<OpenLibraryAuthorWorkEntry>? Entries { get; init; }
}

internal sealed class OpenLibraryAuthorWorkEntry
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("authors")]
    public List<OpenLibraryAuthorRef>? Authors { get; init; }

    [JsonPropertyName("first_publish_date")]
    public int? FirstPublishDate { get; init; }

    [JsonPropertyName("covers")]
    public List<int>? Covers { get; init; }
}

internal sealed class OpenLibraryAuthorRef
{
    [JsonPropertyName("author")]
    public OpenLibraryAuthorKey? Author { get; init; }
}
