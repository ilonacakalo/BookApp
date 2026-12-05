using BookApp.Application.Mappings;
using BookApp.Application.Security;
using BookApp.Contracts;
using BookApp.Domain.Entities;
using BookApp.Domain.Repositories;

namespace BookApp.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordService _passwordService;

    public UserService(IUserRepository userRepository, IUnitOfWork unitOfWork, IPasswordService passwordService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordService = passwordService;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterRequest registerRequest, CancellationToken cancellationToken = default)
    {
        var email = registerRequest.Email.Trim().ToLowerInvariant();
        var username = registerRequest.Username.Trim();

        if (await _userRepository.EmailExistsAsync(email, cancellationToken))
        {
            return RegisterResult.EmailTaken;
        }

        if (await _userRepository.UsernameExistsAsync(username, cancellationToken))
        {
            return RegisterResult.UsernameTaken;
        }

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = _passwordService.Hash(registerRequest.Password)
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RegisterResult.Success;
    }

    public async Task<UserResponse?> LoginAsync(LoginRequest loginRequest, CancellationToken cancellationToken = default)
    {
        var username = loginRequest.Username.Trim();

        var user = await _userRepository.GetByUsernameAsync(username, cancellationToken);
        if (user == null || !_passwordService.Verify(loginRequest.Password, user.PasswordHash))
        {
            return null;
        }

        return user.ToResponse();
    }

    public async Task<(ProfileUpdateResult Result, UserResponse? User)> UpdateProfileAsync(
        int userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return (ProfileUpdateResult.NotFound, null);
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var username = request.Username.Trim();

        if (await _userRepository.EmailExistsForOtherUserAsync(userId, email, cancellationToken))
        {
            return (ProfileUpdateResult.EmailTaken, null);
        }

        if (await _userRepository.UsernameExistsForOtherUserAsync(userId, username, cancellationToken))
        {
            return (ProfileUpdateResult.UsernameTaken, null);
        }

        user.Email = email;
        user.Username = username;

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return (ProfileUpdateResult.Success, user.ToResponse());
    }

    public async Task<ChangePasswordResult> ChangePasswordAsync(
        int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return ChangePasswordResult.NotFound;
        }

        if (!_passwordService.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return ChangePasswordResult.WrongPassword;
        }

        // BCrypt generates a new salt on every Hash call
        user.PasswordHash = _passwordService.Hash(request.NewPassword);

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ChangePasswordResult.Success;
    }
}
