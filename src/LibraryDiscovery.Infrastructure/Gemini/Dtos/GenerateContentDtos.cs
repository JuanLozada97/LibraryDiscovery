using System.Text.Json.Serialization;

namespace LibraryDiscovery.Infrastructure.Gemini.Dtos;

public sealed class GenerateContentRequest
{
    [JsonPropertyName("contents")]
    public List<Content> Contents { get; set; } = new();

    [JsonPropertyName("generationConfig")]
    public GenerationConfig? GenerationConfig { get; set; }
}

public sealed class Content
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = "user";

    [JsonPropertyName("parts")]
    public List<Part> Parts { get; set; } = new();
}

public sealed class Part
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

public sealed class GenerationConfig
{
    [JsonPropertyName("responseMimeType")]
    public string? ResponseMimeType { get; set; }

    [JsonPropertyName("responseSchema")]
    public object? ResponseSchema { get; set; }

    [JsonPropertyName("temperature")]
    public double? Temperature { get; set; }

    [JsonPropertyName("maxOutputTokens")]
    public int? MaxOutputTokens { get; set; }
}

public sealed class GenerateContentResponse
{
    [JsonPropertyName("candidates")]
    public List<Candidate> Candidates { get; set; } = new();
}

public sealed class Candidate
{
    [JsonPropertyName("content")]
    public Content? Content { get; set; }
}