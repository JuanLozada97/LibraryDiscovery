using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.OpenLibrary.Dtos;

public sealed class WorkDto
{
    [JsonPropertyName("description")]
    public object? Description { get; set; } 
    
    [JsonPropertyName("subjects")]
    public List<string>? Subjects { get; set; }
}