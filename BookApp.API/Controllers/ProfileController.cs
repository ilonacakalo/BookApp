using BookApp.API.Services;
using BookApp.Contracts;
using BookApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/profile")]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthSessionService _authSessionService;

    public ProfileController(IUserService userService, IAuthSessionService authSessionService)
    {
        _userService = userService;
        _authSessionService = authSessionService;
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile(UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var userId = _authSessionService.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var (result, user) = await _userService.UpdateProfileAsync(userId.Value, request, cancellationToken);

        switch (result)
        {
            case ProfileUpdateResult.NotFound:
                return Unauthorized();
            case ProfileUpdateResult.EmailTaken:
                return Conflict("An account with this email already exists");
            case ProfileUpdateResult.UsernameTaken:
                return Conflict("An account with this username already exists");
        }

        // Refresh the cookie so the claims contain the new username and email
        await _authSessionService.RefreshAsync(user!);

        return Ok(user);
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var userId = _authSessionService.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var result = await _userService.ChangePasswordAsync(userId.Value, request, cancellationToken);

        return result switch
        {
            ChangePasswordResult.NotFound => Unauthorized(),
            ChangePasswordResult.WrongPassword => BadRequest("Current password is incorrect"),
            _ => NoContent()
        };
    }
}
