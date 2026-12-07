using System.Net;
using System.Net.Http.Json;
using BookApp.Contracts;

namespace BookApp.Tests.Integration;

public class BookFilterSortTests : IClassFixture<BookAppFactory>, IAsyncLifetime
{
    private readonly BookAppFactory _factory;

    public BookFilterSortTests(BookAppFactory factory)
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
            Email = "filterer@test.com",
            Username = "filterer",
            Password = "Lozinka123"
        });
        await client.PostAsJsonAsync("api/login",
            new LoginRequest { Username = "filterer", Password = "Lozinka123" });

        return client;
    }

    private async Task<BookSearchResponse> SearchAsync(string queryString)
    {
        var client = await CreateLoggedInClientAsync();

        var response = await client.GetAsync($"api/books/search?{queryString}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<BookSearchResponse>())!;
    }

    private Task<int> SubjectIdAsync(string name) => TestCatalog.SubjectIdAsync(_factory, name);

    private static List<string> Titles(BookSearchResponse result) => result.Items.Select(b => b.Title).ToList();
    
    [Fact]
    public async Task Subjects_ReturnsAllSubjectsOrderedByName()
    {
        var client = await CreateLoggedInClientAsync();

        var subjects = await client.GetFromJsonAsync<List<SubjectResponse>>("api/subjects");

        Assert.Equal(
            [TestCatalog.Algorithms, TestCatalog.Databases, TestCatalog.Mathematics, TestCatalog.Physics, TestCatalog.SoftwareEngineering],
            subjects!.Select(s => s.Name));
    }

    [Fact]
    public async Task Subjects_WithoutLogin_ReturnsUnauthorized()
    {
        var response = await _factory.CreateClient().GetAsync("api/subjects");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    public async Task Filter_BySubject_ReturnsOnlyBooksWithThatSubject()
    {
        var result = await SearchAsync($"subjectId={await SubjectIdAsync(TestCatalog.Databases)}");

        Assert.Equal([TestCatalog.DatabaseSystemConcepts, TestCatalog.DesigningDataIntensive], Titles(result));
    }

    [Fact]
    public async Task Filter_BySubject_ExcludesArchivedBooks()
    {
        var result = await SearchAsync($"subjectId={await SubjectIdAsync(TestCatalog.SoftwareEngineering)}");

        Assert.Equal(
            [TestCatalog.CleanCode, TestCatalog.CodeComplete, TestCatalog.DesigningDataIntensive, TestCatalog.PragmaticProgrammer],
            Titles(result));
    }

    [Fact]
    public async Task Filter_BySubjectWithoutBooks_ReturnsEmpty()
    {
        var result = await SearchAsync($"subjectId={await SubjectIdAsync(TestCatalog.Physics)}");

        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task Filter_UnknownSubjectId_ReturnsEmpty()
    {
        var result = await SearchAsync("subjectId=999999");

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }
    
    [Fact]
    public async Task Filter_AvailableOnly_ReturnsBooksWithAnAvailableCopy()
    {
        var result = await SearchAsync("availableOnly=true");

        Assert.Equal(
            [TestCatalog.CleanCode, TestCatalog.CodeComplete, TestCatalog.DatabaseSystemConcepts, TestCatalog.DesigningDataIntensive],
            Titles(result));
        Assert.All(result.Items, book => Assert.True(book.IsAvailable));
    }

    [Fact]
    public async Task Filter_AvailableOnlyFalse_ReturnsAllActiveBooks()
    {
        var result = await SearchAsync("availableOnly=false");

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder.Length, result.TotalCount);
    }
    
    [Fact]
    public async Task Filter_SubjectAndAvailability_Combined()
    {
        var subjectId = await SubjectIdAsync(TestCatalog.SoftwareEngineering);

        var result = await SearchAsync($"subjectId={subjectId}&availableOnly=true");

        Assert.Equal([TestCatalog.CleanCode, TestCatalog.CodeComplete, TestCatalog.DesigningDataIntensive], Titles(result));
    }

    [Fact]
    public async Task Filter_QuerySubjectAndAvailability_Combined()
    {
        var subjectId = await SubjectIdAsync(TestCatalog.SoftwareEngineering);

        var result = await SearchAsync($"query=code&subjectId={subjectId}&availableOnly=true");

        Assert.Equal([TestCatalog.CleanCode, TestCatalog.CodeComplete], Titles(result));
    }

    [Fact]
    public async Task Search_QueryStringBuiltByClient_IsBoundByTheApi()
    {
        var request = new BookSearchRequest
        {
            Query = "  code ",
            SubjectId = await SubjectIdAsync(TestCatalog.SoftwareEngineering),
            AvailableOnly = true,
            Sort = BookSortOption.Rating,
            PageSize = 1
        };

        var result = await SearchAsync(request.ToQueryString());

        Assert.Equal([TestCatalog.CleanCode], Titles(result));
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.PageSize);
    }

    [Fact]
    public async Task Filter_CombinationWithoutOverlap_ReturnsEmpty()
    {
        var subjectId = await SubjectIdAsync(TestCatalog.Mathematics);

        var result = await SearchAsync($"subjectId={subjectId}&availableOnly=true");

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task Filter_NoFilterParameters_ReturnsWholeCatalog()
    {
        var result = await SearchAsync(string.Empty);

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder, Titles(result));
    }
    
    [Fact]
    public async Task Sort_Omitted_DefaultsToTitle()
    {
        var result = await SearchAsync(string.Empty);

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder, Titles(result));
    }

    [Fact]
    public async Task Sort_ByTitle_ReturnsAlphabeticalOrder()
    {
        var result = await SearchAsync("sort=Title");

        Assert.Equal(TestCatalog.ActiveTitlesInTitleOrder, Titles(result));
    }

    [Fact]
    public async Task Sort_ByRating_RatedFirstByAverageThenReviewCountThenTitle()
    {
        var result = await SearchAsync("sort=Rating");

        Assert.Equal(TestCatalog.ActiveTitlesInRatingOrder, Titles(result));
    }

    [Fact]
    public async Task Sort_ByNewest_NewestYearFirstAndUnknownYearLast()
    {
        var result = await SearchAsync("sort=Newest");

        Assert.Equal(TestCatalog.ActiveTitlesInNewestOrder, Titles(result));
    }

    [Fact]
    public async Task Sort_WithinSubjectFilter_ByRating()
    {
        var subjectId = await SubjectIdAsync(TestCatalog.SoftwareEngineering);

        var result = await SearchAsync($"subjectId={subjectId}&sort=Rating");

        Assert.Equal(
            [TestCatalog.PragmaticProgrammer, TestCatalog.CleanCode, TestCatalog.DesigningDataIntensive, TestCatalog.CodeComplete],
            Titles(result));
    }

    [Fact]
    public async Task Sort_IsAppliedBeforePaging()
    {
        var pages = new List<string>();
        for (var page = 1; page <= 3; page++)
        {
            pages.AddRange(Titles(await SearchAsync($"sort=Rating&page={page}&pageSize=3")));
        }

        Assert.Equal(TestCatalog.ActiveTitlesInRatingOrder, pages);
    }

    [Fact]
    public async Task Sort_NameIsCaseInsensitive()
    {
        var result = await SearchAsync("sort=rating");

        Assert.Equal(TestCatalog.ActiveTitlesInRatingOrder, Titles(result));
    }
    
    [Theory]
    [InlineData("sort=Popularity")]
    [InlineData("sort=99")]
    [InlineData("subjectId=abc")]
    [InlineData("subjectId=0")]
    [InlineData("availableOnly=maybe")]
    public async Task FilterSort_MalformedParameter_ReturnsBadRequest(string queryString)
    {
        var client = await CreateLoggedInClientAsync();

        var response = await client.GetAsync($"api/books/search?{queryString}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
