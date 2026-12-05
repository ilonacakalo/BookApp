using System.Net;
using System.Net.Http.Json;
using BookApp.Contracts;

namespace BookApp.Tests.Integration;

public class ProfileTests : IClassFixture<BookAppFactory>
{
    private readonly BookAppFactory _factory;

    public ProfileTests(BookAppFactory factory)
    {
        _factory = factory;
    }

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

    [Fact]
    public async Task UpdateProfile_WithoutLogin_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PutAsJsonAsync("api/profile",
            new UpdateProfileRequest { Username = "ana", Email = "ana@test.com" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProfile_ValidData_ReturnsUpdatedUserAndRefreshesSession()
    {
        var client = await CreateLoggedInClientAsync("profana");

        var response = await client.PutAsJsonAsync("api/profile",
            new UpdateProfileRequest { Username = "profana2", Email = "profana2@test.com" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<UserResponse>();
        Assert.Equal("profana2", updated!.Username);

        var me = await client.GetFromJsonAsync<UserResponse>("api/me");
        Assert.Equal("profana2", me!.Username);
        Assert.Equal("profana2@test.com", me.Email);
    }

    [Fact]
    public async Task UpdateProfile_UsernameUsedByOtherUser_ReturnsConflict()
    {
        await CreateLoggedInClientAsync("profivo");
        var client = await CreateLoggedInClientAsync("profmarko");

        var response = await client.PutAsJsonAsync("api/profile",
            new UpdateProfileRequest { Username = "profivo", Email = "profmarko@test.com" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("An account with this username already exists", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task UpdateProfile_EmailUsedByOtherUser_ReturnsConflict()
    {
        await CreateLoggedInClientAsync("profpetra");
        var client = await CreateLoggedInClientAsync("profluka");

        var response = await client.PutAsJsonAsync("api/profile",
            new UpdateProfileRequest { Username = "profluka", Email = "profpetra@test.com" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("An account with this email already exists", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ChangePassword_CorrectCurrentPassword_AllowsLoginWithNewPassword()
    {
        var client = await CreateLoggedInClientAsync("profmaja");

        var response = await client.PostAsJsonAsync("api/profile/change-password",
            new ChangePasswordRequest { CurrentPassword = "Lozinka123", NewPassword = "NovaLozinka1" });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var login = await _factory.CreateClient().PostAsJsonAsync("api/login",
            new LoginRequest { Username = "profmaja", Password = "NovaLozinka1" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_WrongCurrentPassword_ReturnsBadRequest()
    {
        var client = await CreateLoggedInClientAsync("profiva");

        var response = await client.PostAsJsonAsync("api/profile/change-password",
            new ChangePasswordRequest { CurrentPassword = "Wrong1234", NewPassword = "NovaLozinka1" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Current password is incorrect", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ChangePassword_WeakNewPassword_ReturnsBadRequest()
    {
        var client = await CreateLoggedInClientAsync("profnika");

        var response = await client.PostAsJsonAsync("api/profile/change-password",
            new ChangePasswordRequest { CurrentPassword = "Lozinka123", NewPassword = "weak" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
