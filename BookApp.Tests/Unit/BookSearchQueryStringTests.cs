using BookApp.Contracts;

namespace BookApp.Tests.Unit;

public class BookSearchQueryStringTests
{
    [Fact]
    public void ToQueryString_DefaultRequest_ContainsOnlySortAndPaging()
    {
        var queryString = new BookSearchRequest().ToQueryString();

        Assert.Equal($"sort=Title&page=1&pageSize={BookSearchRules.DefaultPageSize}", queryString);
    }

    [Fact]
    public void ToQueryString_TrimsAndEscapesQuery()
    {
        var queryString = new BookSearchRequest { Query = "  c# & go " }.ToQueryString();

        Assert.StartsWith("query=c%23%20%26%20go&", queryString);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToQueryString_BlankQuery_IsLeftOut(string? query)
    {
        var queryString = new BookSearchRequest { Query = query }.ToQueryString();

        Assert.DoesNotContain("query=", queryString);
    }

    [Fact]
    public void ToQueryString_AllParameters_AreIncluded()
    {
        var queryString = new BookSearchRequest
        {
            Query = "algorithms",
            SubjectId = 5,
            AvailableOnly = true,
            Sort = BookSortOption.Rating,
            Page = 2,
            PageSize = 10
        }.ToQueryString();

        Assert.Equal("query=algorithms&subjectId=5&availableOnly=true&sort=Rating&page=2&pageSize=10", queryString);
    }

    [Fact]
    public void ToQueryString_AvailableOnlyFalse_IsLeftOut()
    {
        var queryString = new BookSearchRequest { AvailableOnly = false }.ToQueryString();

        Assert.DoesNotContain("availableOnly", queryString);
    }
}
