using System.Net;
using System.Text.Json;
using System.Web;
using LibraryDiscovery.Application.Ports;
using LibraryDiscovery.Domain.Models;
using LibraryDiscovery.Infrastructure.OpenLibrary.Dtos;
using Microsoft.Extensions.Options;

namespace LibraryDiscovery.Infrastructure.OpenLibrary;

public sealed class OpenLibraryClient : IBookCatalogClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly OpenLibraryOptions _options;

    public OpenLibraryClient(HttpClient http, IOptions<OpenLibraryOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<BookCandidate>> SearchAsync(
        SearchQuery query,
        int limit,
        CancellationToken ct)
    {
        var q = !string.IsNullOrWhiteSpace(query.Isbn)
            ? query.Isbn!
            : string.Join(' ', query.Tokens.Take(12));

        if (string.IsNullOrWhiteSpace(q))
            return Array.Empty<BookCandidate>();

        var url = BuildSearchUrl(q, limit);

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd(_options.UserAgent);

        using var res = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);

        if (res.StatusCode == HttpStatusCode.TooManyRequests)
            throw new HttpRequestException("OpenLibrary rate limit hit (429).");

        res.EnsureSuccessStatusCode();

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        var payload = await JsonSerializer.DeserializeAsync<SearchResponseDto>(stream, JsonOpts, ct)
                      ?? new SearchResponseDto();

        return payload.Docs
            .Select(MapToCandidate)
            .Where(x => x is not null)
            .Select(x => x!)
            .ToList();
    }

    public async Task<WorkDetails?> GetWorkAsync(string workId, CancellationToken ct)
    {
        var url = BuildPathUrl(string.Format(_options.WorkPathTemplate, workId));

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd(_options.UserAgent);

        using var res = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        res.EnsureSuccessStatusCode();

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        var dto = await JsonSerializer.DeserializeAsync<WorkDto>(stream, JsonOpts, ct);

        if (dto is null)
            return null;

        var description = ExtractText(dto.Description);
        var subjects = (dto.Subjects ?? new()).Take(20).ToList();

        return new WorkDetails(workId, description, subjects);
    }

    public async Task<AuthorDetails?> GetAuthorAsync(string authorId, CancellationToken ct)
    {
        var url = BuildPathUrl(string.Format(_options.AuthorPathTemplate, authorId));

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd(_options.UserAgent);

        using var res = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        res.EnsureSuccessStatusCode();

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        var dto = await JsonSerializer.DeserializeAsync<AuthorDto>(stream, JsonOpts, ct);

        if (dto is null || string.IsNullOrWhiteSpace(dto.Name))
            return null;

        var bio = ExtractText(dto.Bio);

        return new AuthorDetails(authorId, dto.Name!, bio);
    }

    public async Task<IReadOnlyList<BookCandidate>> GetAuthorWorksAsync(
        string authorId,
        int limit,
        int offset,
        CancellationToken ct)
    {
        limit = Math.Clamp(limit, 1, 100);
        offset = Math.Max(0, offset);

        var baseUrl = BuildPathUrl(string.Format(_options.AuthorWorksPathTemplate, authorId));
        var url = $"{baseUrl}?limit={limit}&offset={offset}";

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.UserAgent.ParseAdd(_options.UserAgent);

        using var res = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        res.EnsureSuccessStatusCode();

        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        var dto = await JsonSerializer.DeserializeAsync<AuthorWorksResponseDto>(stream, JsonOpts, ct)
                  ?? new AuthorWorksResponseDto();

        return dto.Entries
            .Select(e =>
            {
                if (string.IsNullOrWhiteSpace(e.Key) || string.IsNullOrWhiteSpace(e.Title))
                    return null;

                var workId = NormalizeWorkId(e.Key);

                var coverId = e.Covers?.FirstOrDefault();
                var coverUrl = coverId.HasValue
                    ? $"https://covers.openlibrary.org/b/id/{coverId.Value}-M.jpg"
                    : null;

                return new BookCandidate(
                    WorkId: workId,
                    Title: e.Title!,
                    Authors: Array.Empty<string>(),
                    FirstPublishYear: TryParseYear(e.FirstPublishDate),
                    CoverUrl: coverUrl,
                    Source: "OpenLibrary"
                );
            })
            .Where(x => x is not null)
            .Select(x => x!)
            .ToList();
    }

    private string BuildSearchUrl(string q, int limit)
    {
        var baseUri = _options.BaseUrl.TrimEnd('/');
        var path = _options.SearchPath.StartsWith("/") ? _options.SearchPath : "/" + _options.SearchPath;

        var qs = HttpUtility.ParseQueryString(string.Empty);
        qs["q"] = q;
        qs["limit"] = Math.Clamp(limit, 1, 100).ToString();

        return $"{baseUri}{path}?{qs}";
    }

    private string BuildPathUrl(string path)
    {
        var baseUri = _options.BaseUrl.TrimEnd('/');
        var p = path.StartsWith("/") ? path : "/" + path;
        return $"{baseUri}{p}";
    }

    private static string NormalizeWorkId(string key)
    {
        var k = key.Trim();

        if (k.StartsWith("/works/", StringComparison.OrdinalIgnoreCase))
            k = k["/works/".Length..];

        if (k.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            k = k[..^".json".Length];

        return k;
    }

    private static string? ExtractText(object? value)
    {
        if (value is null) return null;
        if (value is string s) return s;

        if (value is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.String)
                return je.GetString();

            if (je.ValueKind == JsonValueKind.Object &&
                je.TryGetProperty("value", out var v) &&
                v.ValueKind == JsonValueKind.String)
                return v.GetString();
        }

        return value.ToString();
    }

    private static int? TryParseYear(string? date)
    {
        if (string.IsNullOrWhiteSpace(date)) return null;
        if (date.Length >= 4 && int.TryParse(date[..4], out var y)) return y;
        return null;
    }

    private static BookCandidate? MapToCandidate(SearchDocDto d)
{
    if (string.IsNullOrWhiteSpace(d.Title) || string.IsNullOrWhiteSpace(d.Key))
        return null;

    var workId = NormalizeWorkId(d.Key);

    var authors = (d.AuthorName ?? new List<string>())
        .Where(a => !string.IsNullOrWhiteSpace(a))
        .Take(5)
        .ToList();

    string? coverUrl = d.CoverI.HasValue
        ? $"https://covers.openlibrary.org/b/id/{d.CoverI.Value}-M.jpg"
        : null;

    return new BookCandidate(
        WorkId: workId,
        Title: d.Title!,
        Authors: authors,
        FirstPublishYear: d.FirstPublishYear,
        CoverUrl: coverUrl,
        Source: "OpenLibrary"
    );
}
}