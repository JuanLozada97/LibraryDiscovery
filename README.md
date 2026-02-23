# Library Discovery

A .NET 8 Web API that takes a messy plain-text blob (title, author, or keywords) and finds the book it most likely refers to, using [Open Library](https://openlibrary.org) for search. Results are ranked by a matching hierarchy and include short explanations.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Quick start

```bash
cd src/LibraryDiscovery.Api
dotnet run
```

- **API**: `https://localhost:5xxx` (or the port shown in the console)
- **Swagger UI**: `https://localhost:5xxx/swagger`

### Example request

```bash
curl -X POST "https://localhost:5001/api/discover" \
  -H "Content-Type: application/json" \
  -d "{\"text\": \"The Lord of the Rings by J.R.R. Tolkien\"}"
```

### Example response

```json
{
  "singleMatch": {
    "workId": "/works/OL27448W",
    "title": "The Lord of the Rings",
    "authors": ["J.R.R. Tolkien"],
    "firstPublishYear": 1954,
    "coverUrl": "https://covers.openlibrary.org/b/id/14625765-M.jpg",
    "matchRank": "ExactTitlePrimaryAuthor",
    "matchReason": "Exact title match and the author is the primary author of this work."
  },
  "candidates": [...],
  "hasClearWinner": true,
  "queryInterpretation": {
    "extractedTitle": "The Lord of the Rings",
    "extractedAuthors": ["J.R.R. Tolkien"],
    "keywords": ["the", "lord", "rings", "j", "r", "tolkien"]
  }
}
```

## API

| Method | Endpoint        | Description |
|--------|-----------------|-------------|
| POST   | `/api/discover` | Discover book(s) from a text blob. Body: `{ "text": "..." }`. |

- **Validation**: `text` is required and must be non-empty (400 if missing).
- **Result**: Up to 5 candidates, ordered by match strength, each with `matchRank` and `matchReason` (1–2 sentences).
- **Clear winner**: When there is exactly one best match (exact title + primary author), `singleMatch` is set and `hasClearWinner` is `true`.

## Matching hierarchy

Results are ranked in this order (strongest first):

1. **ExactTitlePrimaryAuthor** – Normalized title and primary author both match.
2. **ExactTitleContributorOnly** – Exact title match; author is a contributor, not primary.
3. **NearMatchTitleAuthor** – Title is a close match and author is associated with the work.
4. **AuthorOnlyFallback** – No strong title match; returns top works by the matched author (from Open Library “works by author”).

## Data source

The app uses the [Open Library APIs](https://openlibrary.org/developers/api):

- **Search**: `GET https://openlibrary.org/search.json` (title/author or `q`).
- **Work details**: `GET https://openlibrary.org/works/{work_id}.json` (author roles for primary vs contributor).
- **Works by author**: `GET https://openlibrary.org/authors/{author_id}/works.json` (author-only fallback).
- **Author search**: `GET https://openlibrary.org/search/authors.json` (resolve author name to ID).

No API key is required.

## Solution structure (Clean Architecture)

```
src/
├── LibraryDiscovery.Api          # Web API, endpoints, DI
├── LibraryDiscovery.Application  # Use cases, text extraction, ranking
├── LibraryDiscovery.Domain       # Models, interfaces (no external deps)
├── LibraryDiscovery.Infrastructure  # Open Library HTTP clients
└── LibraryDiscovery.Tests        # Unit tests
```

- **Domain**: `ExtractedQuery`, `BookCandidate`, `MatchRank`, `DiscoveryResult`, and interfaces (`ITextExtractor`, `IBookSearchService`, `IWorkDetailsService`, etc.).
- **Application**: `BlobTextExtractor`, `LibraryDiscoveryService` (orchestration and ranking).
- **Infrastructure**: Open Library implementations and HTTP DTOs.
- **Api**: `POST /api/discover`, request/response DTOs, validation, error handling.

## Build and test

```bash
# Build
dotnet build

# Run tests
dotnet test
```

## License

Use and adapt as needed for your project.
