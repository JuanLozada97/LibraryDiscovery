using System.Text.Json;
using LibraryDiscovery.Application.Ports;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Domain.Plans;
using LibraryDiscovery.Infrastructure.Gemini.Dtos;
using Microsoft.Extensions.Options;

namespace LibraryDiscovery.Infrastructure.Gemini;

public sealed class GeminiPlanner : IGenerativePlanner
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly GeminiOptions _options;

    public GeminiPlanner(HttpClient http, IOptions<GeminiOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<DiscoveryPlan> BuildPlanAsync(string blob, SearchQuery parsed, CancellationToken ct)
    {
        var apiKey = Environment.GetEnvironmentVariable(_options.ApiKeyEnvVar);
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException($"Missing Gemini API key. Set env var {_options.ApiKeyEnvVar}.");

        var prompt = BuildPrompt(blob, parsed);

        var req = new GenerateContentRequest
        {
            Contents = new List<Content>
            {
                new Content
                {
                    Role = "user",
                    Parts = new List<Part> { new Part { Text = prompt } }
                }
            },
            GenerationConfig = new GenerationConfig
            {
                ResponseMimeType = "application/json",
                ResponseSchema = BuildPlanSchema(),
                Temperature = 0.2,
                MaxOutputTokens = 700
            }
        };

        var url = $"{_options.BaseUrl.TrimEnd('/')}/{_options.ApiVersion}/models/{_options.Model}:generateContent";

        using var httpReq = new HttpRequestMessage(HttpMethod.Post, url);
        httpReq.Headers.Add("x-goog-api-key", apiKey); // Gemini auth header :contentReference[oaicite:3]{index=3}
        httpReq.Content = new StringContent(JsonSerializer.Serialize(req, JsonOpts));
        httpReq.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

        using var res = await _http.SendAsync(httpReq, ct);
        res.EnsureSuccessStatusCode();

        var raw = await res.Content.ReadAsStringAsync(ct);
        var gen = JsonSerializer.Deserialize<GenerateContentResponse>(raw, JsonOpts);

        var jsonText = gen?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
        if (string.IsNullOrWhiteSpace(jsonText))
            throw new InvalidOperationException("Gemini returned empty plan.");

        // Parse plan
        var plan = ParsePlan(jsonText);

        // Guardrail básico: si no trae search, le metemos uno mínimo
        if (!plan.Actions.Any(a => a is SearchAction))
        {
            var q = !string.IsNullOrWhiteSpace(parsed.Isbn)
                ? parsed.Isbn!
                : string.Join(' ', parsed.Tokens.Take(12));

            plan = plan with
            {
                Actions = new DiscoveryAction[] { new SearchAction(q, 50) }.Concat(plan.Actions).ToList()
            };
        }

        return plan;
    }

    private static DiscoveryPlan ParsePlan(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        string intent = root.TryGetProperty("intent", out var i) ? i.GetString() ?? "discover_book" : "discover_book";
        string? explanation = root.TryGetProperty("explanation", out var e) ? e.GetString() : null;

        var actions = new List<DiscoveryAction>();
        if (root.TryGetProperty("actions", out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            foreach (var a in arr.EnumerateArray())
            {
                var type = a.GetProperty("type").GetString()?.ToLowerInvariant();

                if (type == "search")
                {
                    var q = a.GetProperty("query").GetString() ?? "";
                    var limit = a.TryGetProperty("limit", out var l) && l.TryGetInt32(out var li) ? li : 50;
                    actions.Add(new SearchAction(q, limit));
                }
                else if (type == "work")
                {
                    var workId = a.GetProperty("workId").GetString() ?? "";
                    if (!string.IsNullOrWhiteSpace(workId))
                        actions.Add(new WorkAction(workId));
                }
                else if (type == "author")
                {
                    var authorId = a.GetProperty("authorId").GetString() ?? "";
                    var mode = a.TryGetProperty("mode", out var m) ? (m.GetString() ?? "details") : "details";
                    var limit = a.TryGetProperty("limit", out var l) && l.TryGetInt32(out var li) ? li : 20;

                    if (!string.IsNullOrWhiteSpace(authorId))
                        actions.Add(new AuthorAction(authorId, mode, limit));
                }
            }
        }

        return new DiscoveryPlan(intent, actions, explanation);
    }

    private static string BuildPrompt(string blob, SearchQuery parsed)
    {
        // Este prompt guía al LLM a planear con tus endpoints OpenLibrary
        return
$@"You are a planner for a library discovery workflow.

User input (messy blob):
{blob}

Parsed hints:
- isbn: {parsed.Isbn ?? "(none)"}
- tokens: {string.Join(", ", parsed.Tokens.Take(20))}

Your job:
1) Decide a small action plan to identify the most likely book.
2) Choose which OpenLibrary calls to run:
   - search (uses /search.json): must be first in most cases
   - work (uses /works/{{workId}}.json): enrich top candidate
   - author (uses /authors/{{authorId}}.json or /authors/{{authorId}}/works.json): disambiguate by author

Rules:
- Keep actions <= 6.
- Prefer 1 search, then at most 3 work fetches and 2 author fetches.
- Always output JSON matching the schema.

Return the plan.";
    }

    private static object BuildPlanSchema()
    {
        // “responseSchema” (structured outputs) para forzar JSON válido :contentReference[oaicite:4]{index=4}
        return new
        {
            type = "object",
            required = new[] { "intent", "actions" },
            properties = new
            {
                intent = new { type = "string" },
                explanation = new { type = "string" },
                actions = new
                {
                    type = "array",
                    items = new
                    {
                        type = "object",
                        required = new[] { "type" },
                        properties = new
                        {
                            type = new { type = "string", @enum = new[] { "search", "work", "author" } },
                            query = new { type = "string" },
                            limit = new { type = "integer" },
                            workId = new { type = "string" },
                            authorId = new { type = "string" },
                            mode = new { type = "string", @enum = new[] { "details", "works" } }
                        }
                    }
                }
            }
        };
    }
}