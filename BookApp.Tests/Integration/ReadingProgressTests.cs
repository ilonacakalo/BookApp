using System.Net;
using System.Net.Http.Json;
using BookApp.Contracts;
using BookApp.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookApp.Tests.Integration;

public class ReadingProgressTests : IClassFixture<BookAppFactory>, IAsyncLifetime
{
    private readonly BookAppFactory _factory;

    public ReadingProgressTests(BookAppFactory factory)
    {
        _factory = factory;
    }

    public Task InitializeAsync() => TestCatalog.SeedAsync(_factory);

    public Task DisposeAsync() => Task.CompletedTask;

    private async Task<HttpClient> CreateLoggedInClientAsync(string username)
    {
        var client = _factory.CreateClient();

        await client.PostAsJsonAsync("api/register", new RegisterRequest
        {
            Email = $"{username}@test.com",
            Username = username,
            Password = "Lozinka123"
        });
        await client.PostAsJsonAsync("api/login",
            new LoginRequest { Username = username, Password = "Lozinka123" });

        return client;
    }

    private Task<int> BookIdAsync(string title) => TestCatalog.BookIdAsync(_factory, title);

    private async Task SetPageCountAsync(int bookId, int? pageCount)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();

        var book = await context.Books.SingleAsync(b => b.Id == bookId);
        book.PageCount = pageCount;
        await context.SaveChangesAsync();
    }

    private static async Task<ReadingListItemResponse> SingleItemAsync(HttpClient client) =>
        Assert.Single((await client.GetFromJsonAsync<List<ReadingListItemResponse>>("api/reading-list"))!);

    private static Task<HttpResponseMessage> AddAsync(HttpClient client, int bookId) =>
        client.PostAsJsonAsync("api/reading-list/items", new AddToReadingListRequest { BookId = bookId });

    private static Task<HttpResponseMessage> UpdateProgressAsync(HttpClient client, int bookId,
        UpdateReadingProgressRequest request) =>
        client.PutAsJsonAsync($"api/reading-list/items/{bookId}/progress", request);

    [Fact]
    public async Task UpdateProgress_WithoutLogin_ReturnsUnauthorized()
    {
        var response = await UpdateProgressAsync(_factory.CreateClient(), 1,
            new UpdateReadingProgressRequest { Percent = 10 });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProgress_BookNotInList_ReturnsNotFound()
    {
        var client = await CreateLoggedInClientAsync("rp_notinlist");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);

        var response = await UpdateProgressAsync(client, bookId, new UpdateReadingProgressRequest { Percent = 10 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProgress_Percent_StoresProgressAndStartsReading()
    {
        var client = await CreateLoggedInClientAsync("rp_percent");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);
        await AddAsync(client, bookId);

        var response = await UpdateProgressAsync(client, bookId, new UpdateReadingProgressRequest { Percent = 40 });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var item = await SingleItemAsync(client);
        Assert.Equal(40, item.ProgressPercent);
        Assert.Equal(ReadingListStatus.Reading, item.Status);
        Assert.NotNull(item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public async Task UpdateProgress_ToHundredPercent_MarksBookAsFinished()
    {
        var client = await CreateLoggedInClientAsync("rp_finish");
        var bookId = await BookIdAsync(TestCatalog.CodeComplete);
        await AddAsync(client, bookId);

        var response = await UpdateProgressAsync(client, bookId, new UpdateReadingProgressRequest { Percent = 100 });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var item = await SingleItemAsync(client);
        Assert.Equal(100, item.ProgressPercent);
        Assert.Equal(ReadingListStatus.Finished, item.Status);
        Assert.NotNull(item.FinishedAt);
    }

    [Fact]
    public async Task UpdateProgress_CurrentPage_IsConvertedToPercent()
    {
        var client = await CreateLoggedInClientAsync("rp_page");
        var bookId = await BookIdAsync(TestCatalog.PragmaticProgrammer);
        await SetPageCountAsync(bookId, 300);
        await AddAsync(client, bookId);

        var response = await UpdateProgressAsync(client, bookId, new UpdateReadingProgressRequest { CurrentPage = 150 });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var item = await SingleItemAsync(client);
        Assert.Equal(50, item.ProgressPercent);
        Assert.Equal(ReadingListStatus.Reading, item.Status);
    }

    [Fact]
    public async Task UpdateProgress_LastPage_MarksBookAsFinished()
    {
        var client = await CreateLoggedInClientAsync("rp_lastpage");
        var bookId = await BookIdAsync(TestCatalog.ConcreteMathematics);
        await SetPageCountAsync(bookId, 200);
        await AddAsync(client, bookId);

        var response = await UpdateProgressAsync(client, bookId, new UpdateReadingProgressRequest { CurrentPage = 200 });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var item = await SingleItemAsync(client);
        Assert.Equal(100, item.ProgressPercent);
        Assert.Equal(ReadingListStatus.Finished, item.Status);
    }

    [Fact]
    public async Task UpdateProgress_PageBeyondLastPage_ReturnsBadRequest()
    {
        var client = await CreateLoggedInClientAsync("rp_beyond");
        var bookId = await BookIdAsync(TestCatalog.DatabaseSystemConcepts);
        await SetPageCountAsync(bookId, 100);
        await AddAsync(client, bookId);

        var response = await UpdateProgressAsync(client, bookId, new UpdateReadingProgressRequest { CurrentPage = 101 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, (await SingleItemAsync(client)).ProgressPercent);
    }

    [Fact]
    public async Task UpdateProgress_PageWhenPageCountUnknown_ReturnsBadRequest()
    {
        var client = await CreateLoggedInClientAsync("rp_nopagecount");
        var bookId = await BookIdAsync(TestCatalog.DesigningDataIntensive);
        await SetPageCountAsync(bookId, null);
        await AddAsync(client, bookId);

        var response = await UpdateProgressAsync(client, bookId, new UpdateReadingProgressRequest { CurrentPage = 10 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(10, 10)]
    [InlineData(101, null)]
    [InlineData(-1, null)]
    [InlineData(null, -5)]
    public async Task UpdateProgress_InvalidRequest_ReturnsBadRequest(int? percent, int? page)
    {
        var client = await CreateLoggedInClientAsync($"rp_invalid_{percent}_{page}".Replace('-', 'm'));
        var bookId = await BookIdAsync(TestCatalog.IntroductionToAlgorithms);
        await AddAsync(client, bookId);

        var response = await UpdateProgressAsync(client, bookId,
            new UpdateReadingProgressRequest { Percent = percent, CurrentPage = page });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
