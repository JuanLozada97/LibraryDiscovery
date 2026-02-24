using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary.Dtos;

public sealed class AuthorDto
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("bio")]
    public object? Bio { get; set; }
}