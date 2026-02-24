using LibraryDiscovery.Api.Contracts;
using LibraryDiscovery.Application.Discovery;
using Microsoft.AspNetCore.Mvc;

namespace LibraryDiscovery.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DiscoveryController : ControllerBase
{
    private readonly IBookDiscoveryService _service;

    public DiscoveryController(IBookDiscoveryService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<DiscoveryResponse>> Post([FromBody] DiscoveryRequest request, CancellationToken ct)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Blob))
            return BadRequest("blob is required");

        var (_, results) = await _service.DiscoverAsync(request.Blob, ct);

        var response = new DiscoveryResponse
        {
            Candidates = results.Select(r =>
            {
                var primaryAuthor = r.Candidate.Authors.FirstOrDefault() ?? "";

                return new CandidateDto
                {
                    Title = r.Candidate.Title,
                    Author = primaryAuthor,
                    FirstPublishYear = r.Candidate.FirstPublishYear,
                    CoverUrl = r.Candidate.CoverUrl,
                    OpenLibrary = new OpenLibraryRefDto
                    {
                        WorkId = r.Candidate.WorkId,
                        WorkUrl = $"https://openlibrary.org/works/{r.Candidate.WorkId}"
                    },
                    Explanation = ToOneSentenceExplanation(r)
                };
            }).ToList()
        };

        return Ok(response);
    }

    private static string ToOneSentenceExplanation(LibraryDiscovery.Domain.Models.DiscoveryResult r)
    {
        // Usa campos concretos: title/author/year/isbn detection
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(r.Candidate.Title))
            parts.Add($"Title: \"{r.Candidate.Title}\"");

        var author = r.Candidate.Authors.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(author))
            parts.Add($"Primary author: {author}");

        if (r.Candidate.FirstPublishYear.HasValue)
            parts.Add($"First publish year: {r.Candidate.FirstPublishYear.Value}");

        // Si tus reasons incluyen “ISBN detected…”, lo metemos
        var isbnReason = r.Reasons.FirstOrDefault(x => x.Contains("ISBN", StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(isbnReason))
            parts.Add("ISBN present in input");

        // Una sola frase (separada por punto y coma)
        return string.Join("; ", parts) + ".";
    }
}