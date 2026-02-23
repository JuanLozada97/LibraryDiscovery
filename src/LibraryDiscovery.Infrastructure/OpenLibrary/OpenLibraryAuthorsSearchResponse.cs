using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

internal sealed class OpenLibraryAuthorsSearchResponse
{
    [JsonPropertyName("docs")]
    public List<OpenLibraryAuthorSearchDoc>? Docs { get; init; }
}

internal sealed class OpenLibraryAuthorSearchDoc
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }
}
