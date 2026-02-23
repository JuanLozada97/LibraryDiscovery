using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

internal sealed class OpenLibrarySearchResponse
{
    [JsonPropertyName("num_found")]
    public int NumFound { get; init; }

    [JsonPropertyName("docs")]
    public List<OpenLibrarySearchDoc> Docs { get; init; } = new();
}

internal sealed class OpenLibrarySearchDoc
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("author_name")]
    public List<string>? AuthorName { get; init; }

    [JsonPropertyName("author_key")]
    public List<string>? AuthorKey { get; init; }

    [JsonPropertyName("first_publish_year")]
    public int? FirstPublishYear { get; init; }

    [JsonPropertyName("cover_i")]
    public long? CoverI { get; init; }

    [JsonPropertyName("cover_edition_key")]
    public string? CoverEditionKey { get; init; }
}
