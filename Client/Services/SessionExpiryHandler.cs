using Microsoft.AspNetCore.Components;

namespace Client.Services;

public class SessionExpiryHandler : ISessionExpiryHandler
{
    private readonly AuthStateProvider _authStateProvider;
    private readonly NavigationManager _navigation;

    public SessionExpiryHandler(AuthStateProvider authStateProvider, NavigationManager navigation)
    {
        _authStateProvider = authStateProvider;
        _navigation = navigation;
    }

    public async Task HandleAsync()
    {
        await _authStateProvider.LogoutAsync();
        _navigation.NavigateTo("/login");
    }
}
