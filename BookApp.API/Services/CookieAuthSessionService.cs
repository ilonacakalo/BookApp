using System.Security.Claims;
using BookApp.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace BookApp.API.Services;

public class CookieAuthSessionService : IAuthSessionService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CookieAuthSessionService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private HttpContext HttpContext =>
        _httpContextAccessor.HttpContext
        ?? throw new InvalidOperationException("No active HttpContext.");

    public Task SignInAsync(UserResponse user, bool rememberMe) =>
        SignInCoreAsync(user, new AuthenticationProperties { IsPersistent = rememberMe });

    public async Task RefreshAsync(UserResponse user)
    {
        var current = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await SignInCoreAsync(user, current.Properties ?? new AuthenticationProperties());
    }

    public Task SignOutAsync() =>
        HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    public int? GetCurrentUserId() =>
        int.TryParse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public UserResponse? GetCurrentUser()
    {
        var id = GetCurrentUserId();
        if (id == null)
        {
            return null;
        }

        var principal = HttpContext.User;

        return new UserResponse
        {
            Id = id.Value,
            Username = principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            Email = principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Role = principal.FindFirstValue(ClaimTypes.Role) ?? string.Empty
        };
    }

    private Task SignInCoreAsync(UserResponse user, AuthenticationProperties properties)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), properties);
    }
}
