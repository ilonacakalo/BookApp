using BookApp.API.Services;
using BookApp.Contracts;
using BookApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookApp.API.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IAuthSessionService _authSessionService;

    public AuthController(IUserService userService, IAuthSessionService authSessionService)
    {
        _userService = userService;
        _authSessionService = authSessionService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest registerRequest, CancellationToken cancellationToken)
    {
        var result = await _userService.RegisterAsync(registerRequest, cancellationToken);

        return result switch
        {
            RegisterResult.EmailTaken => Conflict("An account with this email already exists"),
            RegisterResult.UsernameTaken => Conflict("An account with this username already exists"),
            _ => StatusCode(StatusCodes.Status201Created)
        };
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest loginRequest, CancellationToken cancellationToken)
    {
        var user = await _userService.LoginAsync(loginRequest, cancellationToken);

        if (user == null)
        {
            return Unauthorized("Invalid username or password");
        }

        await _authSessionService.SignInAsync(user, loginRequest.RememberMe);

        return Ok(user);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _authSessionService.SignOutAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var user = _authSessionService.GetCurrentUser();

        return user == null ? Unauthorized() : Ok(user);
    }
}
