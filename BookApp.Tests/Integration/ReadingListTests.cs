using System.Net;
using System.Net.Http.Json;
using System.Text;
using BookApp.Contracts;

namespace BookApp.Tests.Integration;

public class ReadingListTests : IClassFixture<BookAppFactory>, IAsyncLifetime
{
    private readonly BookAppFactory _factory;

    public ReadingListTests(BookAppFactory factory)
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

    private static async Task<List<ReadingListItemResponse>> GetListAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<List<ReadingListItemResponse>>("api/reading-list"))!;

    private static Task<HttpResponseMessage> AddAsync(HttpClient client, int bookId,
        ReadingListStatus status = ReadingListStatus.WantToRead) =>
        client.PostAsJsonAsync("api/reading-list/items", new AddToReadingListRequest { BookId = bookId, Status = status });

    private static Task<HttpResponseMessage> ChangeStatusAsync(HttpClient client, int bookId, ReadingListStatus status) =>
        client.PutAsJsonAsync($"api/reading-list/items/{bookId}/status", new UpdateReadingStatusRequest { Status = status });

    private static StringContent Json(string json) => new(json, Encoding.UTF8, "application/json");

    [Fact]
    public async Task Get_WithoutLogin_ReturnsUnauthorized()
    {
        var response = await _factory.CreateClient().GetAsync("api/reading-list");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_NewUser_ReturnsEmptyList()
    {
        var client = await CreateLoggedInClientAsync("rl_empty");

        Assert.Empty(await GetListAsync(client));
    }

    [Fact]
    public async Task Add_Book_ReturnsCreatedAndListsItAsWantToRead()
    {
        var client = await CreateLoggedInClientAsync("rl_add");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);

        var response = await AddAsync(client, bookId);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var item = Assert.Single(await GetListAsync(client));
        Assert.Equal(TestCatalog.CleanCode, item.Book.Title);
        Assert.Equal(ReadingListStatus.WantToRead, item.Status);
        Assert.NotEqual(default, item.AddedAt);
        Assert.Null(item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public async Task Add_WithFinishedStatus_StoresStatusAndDates()
    {
        var client = await CreateLoggedInClientAsync("rl_addfin");
        var bookId = await BookIdAsync(TestCatalog.CodeComplete);

        await AddAsync(client, bookId, ReadingListStatus.Finished);

        var item = Assert.Single(await GetListAsync(client));
        Assert.Equal(ReadingListStatus.Finished, item.Status);
        Assert.NotNull(item.StartedAt);
        Assert.NotNull(item.FinishedAt);
    }

    [Fact]
    public async Task Add_SameBookTwice_ReturnsConflictAndKeepsOneEntry()
    {
        var client = await CreateLoggedInClientAsync("rl_twice");
        var bookId = await BookIdAsync(TestCatalog.PragmaticProgrammer);
        await AddAsync(client, bookId);

        var response = await AddAsync(client, bookId, ReadingListStatus.Reading);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var item = Assert.Single(await GetListAsync(client));
        Assert.Equal(ReadingListStatus.WantToRead, item.Status);
    }

    [Fact]
    public async Task Add_UnknownBook_ReturnsNotFound()
    {
        var client = await CreateLoggedInClientAsync("rl_unknown");

        var response = await AddAsync(client, 999999);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Add_ArchivedBook_ReturnsNotFound()
    {
        var client = await CreateLoggedInClientAsync("rl_archived");
        var bookId = await BookIdAsync(TestCatalog.LegacySystemsHandbook);

        var response = await AddAsync(client, bookId);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Add_InvalidBookId_ReturnsBadRequest()
    {
        var client = await CreateLoggedInClientAsync("rl_badid");

        var response = await AddAsync(client, 0);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("\"Someday\"")]
    [InlineData("99")]
    public async Task Add_InvalidStatus_ReturnsBadRequest(string status)
    {
        var client = await CreateLoggedInClientAsync("rl_badstatus");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);

        var response = await client.PostAsync("api/reading-list/items", Json($"{{\"bookId\":{bookId},\"status\":{status}}}"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_SerializesStatusAsText()
    {
        var client = await CreateLoggedInClientAsync("rl_json");
        await AddAsync(client, await BookIdAsync(TestCatalog.CleanCode), ReadingListStatus.Reading);

        var json = await client.GetStringAsync("api/reading-list");

        Assert.Contains("\"status\":\"Reading\"", json);
    }

    [Fact]
    public async Task ChangeStatus_MovesThroughStatusesAndUpdatesDates()
    {
        var client = await CreateLoggedInClientAsync("rl_change");
        var bookId = await BookIdAsync(TestCatalog.ConcreteMathematics);
        await AddAsync(client, bookId);

        Assert.Equal(HttpStatusCode.NoContent, (await ChangeStatusAsync(client, bookId, ReadingListStatus.Reading)).StatusCode);
        var reading = Assert.Single(await GetListAsync(client));
        Assert.Equal(ReadingListStatus.Reading, reading.Status);
        Assert.NotNull(reading.StartedAt);
        Assert.Null(reading.FinishedAt);

        await ChangeStatusAsync(client, bookId, ReadingListStatus.Finished);
        var finished = Assert.Single(await GetListAsync(client));
        Assert.Equal(ReadingListStatus.Finished, finished.Status);
        Assert.Equal(reading.StartedAt, finished.StartedAt);
        Assert.True(finished.FinishedAt >= finished.StartedAt);

        await ChangeStatusAsync(client, bookId, ReadingListStatus.WantToRead);
        var wantToRead = Assert.Single(await GetListAsync(client));
        Assert.Equal(ReadingListStatus.WantToRead, wantToRead.Status);
        Assert.Null(wantToRead.StartedAt);
        Assert.Null(wantToRead.FinishedAt);
    }

    [Fact]
    public async Task ChangeStatus_BookNotInList_ReturnsNotFound()
    {
        var client = await CreateLoggedInClientAsync("rl_changenf");

        var response = await ChangeStatusAsync(client, await BookIdAsync(TestCatalog.CleanCode), ReadingListStatus.Reading);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"status\":\"Someday\"}")]
    public async Task ChangeStatus_MissingOrInvalidStatus_ReturnsBadRequest(string body)
    {
        var client = await CreateLoggedInClientAsync("rl_changebad");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);
        await AddAsync(client, bookId);

        var response = await client.PutAsync($"api/reading-list/items/{bookId}/status", Json(body));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Remove_BookInList_RemovesIt()
    {
        var client = await CreateLoggedInClientAsync("rl_remove");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);
        await AddAsync(client, bookId);

        var response = await client.DeleteAsync($"api/reading-list/items/{bookId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await GetListAsync(client));
    }

    [Fact]
    public async Task Remove_BookNotInList_ReturnsNotFound()
    {
        var client = await CreateLoggedInClientAsync("rl_removenf");

        var response = await client.DeleteAsync($"api/reading-list/items/{await BookIdAsync(TestCatalog.CleanCode)}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ThenAddAgain_IsAllowed()
    {
        var client = await CreateLoggedInClientAsync("rl_readd");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);
        await AddAsync(client, bookId);
        await client.DeleteAsync($"api/reading-list/items/{bookId}");

        var response = await AddAsync(client, bookId);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Lists_AreSeparatePerUser()
    {
        var ana = await CreateLoggedInClientAsync("rl_ana");
        var ivo = await CreateLoggedInClientAsync("rl_ivo");
        var bookId = await BookIdAsync(TestCatalog.CleanCode);
        await AddAsync(ana, bookId);

        Assert.Single(await GetListAsync(ana));
        Assert.Empty(await GetListAsync(ivo));
        Assert.Equal(HttpStatusCode.Created, (await AddAsync(ivo, bookId)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ChangeStatusAsync(ivo, await BookIdAsync(TestCatalog.CodeComplete), ReadingListStatus.Reading)).StatusCode);
    }
}
