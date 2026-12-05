using BookApp.Contracts;

namespace BookApp.Application.Services;

public interface IUserService
{
    Task<RegisterResult> RegisterAsync(RegisterRequest registerRequest, CancellationToken cancellationToken = default);
    Task<UserResponse?> LoginAsync(LoginRequest loginRequest, CancellationToken cancellationToken = default);
    Task<(ProfileUpdateResult Result, UserResponse? User)> UpdateProfileAsync(int userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<ChangePasswordResult> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
}
