using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

internal sealed class OpenLibraryWorkResponse
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    [JsonPropertyName("authors")]
    public List<OpenLibraryWorkAuthor>? Authors { get; init; }
}

internal sealed class OpenLibraryWorkAuthor
{
    [JsonPropertyName("author")]
    public OpenLibraryAuthorKey? Author { get; init; }

    [JsonPropertyName("type")]
    public OpenLibraryTypeKey? Type { get; init; }
}

internal sealed class OpenLibraryAuthorKey
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }
}

internal sealed class OpenLibraryTypeKey
{
    [JsonPropertyName("key")]
    public string? Key { get; init; }
}
