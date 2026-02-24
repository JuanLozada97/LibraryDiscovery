using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary.Dtos;

public sealed class SearchResponseDto
{
    [JsonPropertyName("docs")]
    public List<SearchDocDto> Docs { get; set; } = new();
}

public sealed class SearchDocDto
{
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("author_name")]
    public List<string>? AuthorName { get; set; }

    [JsonPropertyName("first_publish_year")]
    public int? FirstPublishYear { get; set; }

    [JsonPropertyName("cover_i")]
    public int? CoverI { get; set; }
}