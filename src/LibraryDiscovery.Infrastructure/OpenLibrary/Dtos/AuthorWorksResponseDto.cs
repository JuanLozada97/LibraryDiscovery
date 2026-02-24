using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary.Dtos;

public sealed class AuthorWorksResponseDto
{
    [JsonPropertyName("entries")]
    public List<AuthorWorkEntryDto> Entries { get; set; } = new();
}

public sealed class AuthorWorkEntryDto
{
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("first_publish_date")]
    public string? FirstPublishDate { get; set; }

    [JsonPropertyName("covers")]
    public List<int>? Covers { get; set; }
}