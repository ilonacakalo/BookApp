using BookApp.Contracts;

namespace BookApp.API.Services;

/// <summary>
/// Handles the cookie-based session of the current HTTP request.
/// </summary>
public interface IAuthSessionService
{
    Task SignInAsync(UserResponse user, bool rememberMe);

    /// <summary>
    /// Re-issues the auth cookie with up-to-date claims, keeping the existing persistence settings.
    /// </summary>
    Task RefreshAsync(UserResponse user);

    Task SignOutAsync();
    int? GetCurrentUserId();
    UserResponse? GetCurrentUser();
}
