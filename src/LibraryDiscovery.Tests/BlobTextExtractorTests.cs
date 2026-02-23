using LibraryDiscovery.Application.Services;
using LibraryDiscovery.Domain.Models;
using Xunit;

namespace LibraryDiscovery.Tests;

public class BlobTextExtractorTests
{
    private readonly BlobTextExtractor _extractor = new();

    [Fact]
    public void Extract_EmptyString_ReturnsEmptyQuery()
    {
        var q = _extractor.Extract("");
        Assert.Equal("", q.RawBlob);
        Assert.Equal("", q.Normalized);
        Assert.Null(q.Title);
        Assert.Empty(q.Authors);
        Assert.Empty(q.Keywords);
        Assert.Null(q.Isbn);
    }

    [Fact]
    public void Extract_TitleByAuthor_ParsesTitleAndAuthor()
    {
        var q = _extractor.Extract("The Lord of the Rings by J.R.R. Tolkien");
        Assert.Equal("The Lord of the Rings", q.Title);
        Assert.Single(q.Authors);
        Assert.Contains("J.R.R. Tolkien", q.Authors);
        Assert.NotNull(q.Normalized);
        Assert.NotEmpty(q.Keywords);
    }

    [Fact]
    public void Extract_AuthorPrefix_ParsesAuthor()
    {
        var q = _extractor.Extract("Author: J. K. Rowling");
        Assert.Contains("J. K. Rowling", q.Authors);
    }

    [Fact]
    public void Extract_Isbn13_ExtractsIsbn()
    {
        var q = _extractor.Extract("Some book 9780545010221 end");
        Assert.Equal("9780545010221", q.Isbn);
    }

    [Fact]
    public void Extract_Isbn10_ExtractsIsbn()
    {
        var q = _extractor.Extract("Book 0545010225 here");
        Assert.Equal("0545010225", q.Isbn);
    }

    [Fact]
    public void Extract_CommaSeparatedTitleAndAuthor_ParsesBoth()
    {
        var q = _extractor.Extract("Harry Potter and the Philosopher's Stone, J. K. Rowling");
        Assert.NotNull(q.Title);
        Assert.Contains("J. K. Rowling", q.Authors);
    }

    [Fact]
    public void Extract_OnlyKeywords_ProducesNormalizedAndKeywords()
    {
        var q = _extractor.Extract("lord of the rings tolkien");
        Assert.NotNull(q.Normalized);
        Assert.NotEmpty(q.Keywords);
        Assert.True(q.Keywords.Count >= 2);
    }
}
