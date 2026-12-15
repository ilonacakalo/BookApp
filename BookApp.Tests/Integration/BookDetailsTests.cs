using System.Net;
using System.Net.Http.Json;
using BookApp.Contracts;
using BookApp.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookApp.Tests.Integration;

public class BookDetailsTests : IClassFixture<BookAppFactory>, IAsyncLifetime
{
    private readonly BookAppFactory _factory;

    public BookDetailsTests(BookAppFactory factory)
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
            Email = "details@test.com",
            Username = "detailsreader",
            Password = "Lozinka123"
        });
        await client.PostAsJsonAsync("api/login",
            new LoginRequest { Username = "detailsreader", Password = "Lozinka123" });

        return client;
    }

    private async Task<int> BookIdAsync(string title)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();

        return await context.Books.Where(b => b.Title == title).Select(b => b.Id).SingleAsync();
    }

    [Fact]
    public async Task GetById_WithoutLogin_ReturnsUnauthorized()
    {
        var response = await _factory.CreateClient().GetAsync("api/books/1");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ExistingBook_ReturnsDetails()
    {
        var client = await CreateLoggedInClientAsync();
        var id = await BookIdAsync(TestCatalog.PragmaticProgrammer);

        var response = await client.GetAsync($"api/books/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var book = (await response.Content.ReadFromJsonAsync<BookDetailResponse>())!;
        Assert.Equal(TestCatalog.PragmaticProgrammer, book.Title);
        Assert.Equal(["Andrew Hunt", "David Thomas"], book.Authors);
        Assert.Equal([TestCatalog.SoftwareEngineering], book.Subjects);
        Assert.Equal(5.0, book.AverageRating);
        Assert.Equal(1, book.ReviewCount);
        Assert.False(book.IsAvailable);
        Assert.Equal(0, book.AvailableCopies);
        Assert.Equal(1, book.TotalCopies);
        Assert.Equal("The only copy is currently borrowed", book.AvailabilityStatus);
    }

    [Fact]
    public async Task GetById_UnknownBook_ReturnsNotFound()
    {
        var client = await CreateLoggedInClientAsync();

        var response = await client.GetAsync("api/books/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ArchivedBook_ReturnsNotFound()
    {
        var client = await CreateLoggedInClientAsync();
        var id = await BookIdAsync(TestCatalog.LegacySystemsHandbook);

        var response = await client.GetAsync($"api/books/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
