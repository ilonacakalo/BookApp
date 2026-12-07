using System.Net;
using System.Net.Http.Json;
using BookApp.Contracts;

namespace BookApp.Tests.Integration;

public class BookSearchTests : IClassFixture<BookAppFactory>, IAsyncLifetime
{
    private readonly BookAppFactory _factory;

    public BookSearchTests(BookAppFactory factory)
    {
        _factory = factory;
    }

    public Task InitializeAsync() => TestCatalog.SeedAsync(_factory);

    public Task DisposeAsync() => Task.CompletedTask;

    private async Task<HttpClient> CreateLoggedInClientAsync()
    {
        var client = _factory.CreateClient();
        
        await client.PostAsJsonAsync("api/register", new RegisterRequest
        {
            Email = "searcher@test.com",
            Username = "searcher",
            Password = "Lozinka123"
        });
        await client.PostAsJsonAsync("api/login",
            new LoginRequest { Username = "searcher", Password = "Lozinka123" });

        return client;
    }

    private async Task<BookSearchResponse> SearchAsync(string queryString)
    {
        var client = await CreateLoggedInClientAsync();

        var response = await client.GetAsync($"api/books/search?{queryString}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<BookSearchResponse>())!;
    }

    private static string Query(string text) => $"query={Uri.EscapeDataString(text)}";

    private static List<string> Titles(BookSearchResponse result) => result.Items.Select(b => b.Title).ToList();
    
    [Fact]
    public async Task Search_WithoutLogin_ReturnsUnauthorized()
    {
        var response = await _factory.CreateClient().GetAsync("api/books/search");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Search_QueryLongerThanMaxLength_ReturnsBadRequest()
    {
        var client = await CreateLoggedInClientAsync();

        var response = await client.GetAsync(
            $"api/books/search?{Query(new string('a', BookSearchRules.MaxQueryLength + 1))}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_QueryAtMaxLength_ReturnsOk()
    {
        var result = await SearchAsync(Query(new string('a', BookSearchRules.MaxQueryLength)));

        Assert.Empty(result.Items);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("page=1001")]
    [InlineData("page=2147483647")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=51")]
    public async Task Search_InvalidPaging_ReturnsBadRequest(string queryString)
    {
        var client = await CreateLoggedInClientAsync();

        var response = await client.GetAsync($"api/books/search?{queryString}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Search_PageSizeAtMax_ReturnsOk()
    {
        var result = await SearchAsync($"pageSize={BookSearchRules.MaxPageSize}");

        Assert.Equal(BookSearchRules.MaxPageSize, result.PageSize);
    }
    
    [Fact]
    public async Task Search_ByTitle_ReturnsMatchingBook()
    {
        var result = await SearchAsync(Query("clean code"));

        Assert.Equal([TestCatalog.CleanCode], Titles(result));
    }

    [Fact]
    public async Task Search_ByAuthor_ReturnsBooksByThatAuthor()
    {
        var result = await SearchAsync(Query("kleppmann"));

        Assert.Equal([TestCatalog.DesigningDataIntensive], Titles(result));
    }

    [Fact]
    public async Task Search_ByAuthorName_MatchesAnyAuthorOfABook()
    {
        var result = await SearchAsync(Query("ronald"));

        Assert.Equal([TestCatalog.ConcreteMathematics, TestCatalog.IntroductionToAlgorithms], Titles(result));
    }

    [Fact]
    public async Task Search_BySubject_ReturnsBooksWithThatCourseTopic()
    {
        var result = await SearchAsync(Query("engineering"));

        Assert.Equal(
            [TestCatalog.CleanCode, TestCatalog.CodeComplete, TestCatalog.DesigningDataIntensive, TestCatalog.PragmaticProgrammer],
            Titles(result));
    }

    [Theory]
    [InlineData("CLEAN CODE", TestCatalog.CleanCode)]
    [InlineData("cLeAn CoDe", TestCatalog.CleanCode)]
    [InlineData("KLEPPMANN", TestCatalog.DesigningDataIntensive)]
    [InlineData("ALGORITHMS", TestCatalog.IntroductionToAlgorithms)]
    public async Task Search_IsCaseInsensitive(string query, string expectedTitle)
    {
        var result = await SearchAsync(Query(query));

        Assert.Equal([expectedTitle], Titles(result));
    }

    [Theory]
    [InlineData("pragma", TestCatalog.PragmaticProgrammer)]
    [InlineData("ragmat", TestCatalog.PragmaticProgrammer)]
    [InlineData("klepp", TestCatalog.DesigningDataIntensive)]
    public async Task Search_PartialTerm_Matches(string query, string expectedTitle)
    {
        var result = await SearchAsync(Query(query));

        Assert.Equal([expectedTitle], Titles(result));
    }

    [Fact]
    public async Task Search_TermMatchingTitleAndSubject_ReturnsEachBookOnce()
    {
        var result = await SearchAsync(Query("data"));

        Assert.Equal([TestCatalog.DatabaseSystemConcepts, TestCatalog.DesigningDataIntensive], Titles(result));
        Assert.Equal(2, result.TotalCount);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    public async Task Search_WildcardCharacters_AreMatchedLiterally(string query)
    {
        var result = await SearchAsync(Query(query));

        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task Search_QueryWithSurroundingSpaces_IsTrimmed()
    {
        var result = await SearchAsync(Query("  clean code  "));

        Assert.Equal([TestCatalog.CleanCode], Titles(result));
    }
    
    [Fact]
    public async Task Search_ArchivedBookTitle_ReturnsNoResults()
    {
        var result = await SearchAsync(Query("legacy"));

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task Search_AuthorOfArchivedBookOnly_ReturnsNoResults()
    {
        var result = await SearchAsync(Query("hopper"));

        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Search_WithoutQuery_ReturnsAllActiveBooks()
    {
        var result = await SearchAsync(string.Empty);

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder, Titles(result));
        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder.Length, result.TotalCount);
    }

    [Theory]
    [InlineData("query=")]
    [InlineData("query=%20%20")]
    public async Task Search_BlankQuery_ReturnsAllActiveBooks(string queryString)
    {
        var result = await SearchAsync(queryString);

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder.Length, result.TotalCount);
    }

    [Fact]
    public async Task Search_NoMatch_ReturnsOkWithEmptyItems()
    {
        var result = await SearchAsync(Query("zzzz"));

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }
    
    [Fact]
    public async Task Search_ReturnsBookSummary()
    {
        var result = await SearchAsync(Query("clean code"));

        var book = Assert.Single(result.Items);
        Assert.Equal(2008, book.PublicationYear);
        Assert.Equal(["Robert C. Martin"], book.Authors);
        Assert.Equal([TestCatalog.SoftwareEngineering], book.Subjects);
        Assert.Equal(4.5, book.AverageRating!.Value, 2);
        Assert.Equal(2, book.ReviewCount);
        Assert.True(book.IsAvailable);
    }

    [Fact]
    public async Task Search_MultiAuthorBook_ReturnsAllAuthorsSortedByName()
    {
        var result = await SearchAsync(Query("rivest"));

        var book = Assert.Single(result.Items);
        string[] expectedAuthors = ["Thomas H. Cormen", "Charles E. Leiserson", "Ronald L. Rivest", "Clifford Stein"];
        Assert.Equal(expectedAuthors.Order(), book.Authors.Order());
        Assert.Equal(book.Authors.Order(), book.Authors);
        Assert.Equal([TestCatalog.Algorithms, TestCatalog.Mathematics], book.Subjects);
    }

    [Fact]
    public async Task Search_UnratedBook_HasNoAverageAndZeroReviews()
    {
        var result = await SearchAsync(Query("code complete"));

        var book = Assert.Single(result.Items);
        Assert.Null(book.AverageRating);
        Assert.Equal(0, book.ReviewCount);
    }

    [Fact]
    public async Task Search_BookWithOnlyBorrowedCopies_IsNotAvailable()
    {
        var result = await SearchAsync(Query("pragmatic"));

        Assert.False(Assert.Single(result.Items).IsAvailable);
    }
    
    [Fact]
    public async Task Search_DefaultPaging_ReturnsFirstPageWithDefaultSize()
    {
        var result = await SearchAsync(string.Empty);

        Assert.Equal(1, result.Page);
        Assert.Equal(BookSearchRules.DefaultPageSize, result.PageSize);
    }

    [Fact]
    public async Task Search_PageSize_LimitsItemsButNotTotalCount()
    {
        var result = await SearchAsync("pageSize=3");

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder[..3], Titles(result));
        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder.Length, result.TotalCount);
    }

    [Fact]
    public async Task Search_SecondPage_ReturnsNextItemsWithoutOverlap()
    {
        var result = await SearchAsync("page=2&pageSize=3");

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder[3..6], Titles(result));
        Assert.Equal(2, result.Page);
    }

    [Fact]
    public async Task Search_LastPartialPage_ReturnsRemainingItems()
    {
        var result = await SearchAsync("page=3&pageSize=3");

        Assert.Equal([TestCatalog.PragmaticProgrammer], Titles(result));
    }

    [Fact]
    public async Task Search_PageBeyondEnd_ReturnsEmptyItemsAndTotalCount()
    {
        var result = await SearchAsync("page=10&pageSize=3");

        Assert.Empty(result.Items);
        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder.Length, result.TotalCount);
        Assert.Equal(10, result.Page);
    }

    [Fact]
    public async Task Search_TotalCountReflectsQuery()
    {
        var result = await SearchAsync($"{Query("code")}&pageSize=1");

        Assert.Single(result.Items);
        Assert.Equal(2, result.TotalCount);
    }
}
