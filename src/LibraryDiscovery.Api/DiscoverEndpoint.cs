using LibraryDiscovery.Api.Models;
using LibraryDiscovery.Application.Services;
using LibraryDiscovery.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryDiscovery.Api;

public static class DiscoverEndpoint
{
    public static IEndpointRouteBuilder MapDiscover(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/discover", Discover)
            .WithName("Discover")
            .WithOpenApi()
            .Produces<DiscoverResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status502BadGateway)
            .Produces<ProblemDetails>(StatusCodes.Status503ServiceUnavailable);
        return app;
    }

    private static async Task<IResult> Discover(
        [FromBody] DiscoverRequest? request,
        [FromServices] LibraryDiscoveryService discoveryService,
        CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Text))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["Text"] = new[] { "Text is required and cannot be empty." }
            }, title: "Validation Error", detail: "Provide a non-empty text blob to discover a book.");

        try
        {
            var result = await discoveryService.DiscoverAsync(request.Text.Trim(), cancellationToken).ConfigureAwait(false);
            var response = MapToResponse(result);
            return Results.Ok(response);
        }
        catch (HttpRequestException)
        {
            return Results.Problem("The book search service is temporarily unavailable.", statusCode: StatusCodes.Status502BadGateway, title: "Bad Gateway");
        }
        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Results.StatusCode(StatusCodes.Status499ClientClosedRequest);
        }
        catch (TaskCanceledException)
        {
            return Results.Problem("The request to the book search service timed out.", statusCode: StatusCodes.Status503ServiceUnavailable, title: "Service Unavailable");
        }
    }

    private static DiscoverResponse MapToResponse(DiscoveryResult result)
    {
        return new DiscoverResponse(
            SingleMatch: result.SingleMatch is null ? null : MapCandidate(result.SingleMatch),
            Candidates: result.Candidates.Select(MapCandidate).ToList(),
            HasClearWinner: result.HasClearWinner,
            QueryInterpretation: result.QueryInterpretation is null ? null : new QueryInterpretationDto(
                result.QueryInterpretation.Title,
                result.QueryInterpretation.Authors.ToList(),
                result.QueryInterpretation.Keywords.ToList()
            )
        );
    }

    private static BookCandidateDto MapCandidate(BookCandidate c)
    {
        return new BookCandidateDto(
            c.WorkId,
            c.Title,
            c.Authors.ToList(),
            c.FirstPublishYear,
            c.CoverUrl,
            c.MatchRank.ToString(),
            c.MatchReason
        );
    }
}
