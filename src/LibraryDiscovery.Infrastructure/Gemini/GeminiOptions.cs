namespace LibraryDiscovery.Infrastructure.Gemini;

public sealed class GeminiOptions
{
    public string BaseUrl { get; init; } = "https://generativelanguage.googleapis.com";
    public string ApiVersion { get; init; } = "v1beta";
    public string Model { get; init; } = "gemini-2.5-flash";
    public int TimeoutMs { get; init; } = 8000;

    public string ApiKeyEnvVar { get; init; } = "GEMINI_API_KEY";
}