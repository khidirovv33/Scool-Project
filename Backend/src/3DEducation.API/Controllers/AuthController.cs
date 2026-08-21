using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Auth.Commands;
using _3DEducation.Application.Auth.DTOs;
using _3DEducation.Application.Users.DTOs;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterCommandHandler _register;
    private readonly LoginCommandHandler _login;
    private readonly RefreshTokenCommandHandler _refresh;
    private readonly LogoutCommandHandler _logout;

    public AuthController(
        RegisterCommandHandler register,
        LoginCommandHandler login,
        RefreshTokenCommandHandler refresh,
        LogoutCommandHandler logout)
    {
        _register = register;
        _login = login;
        _refresh = refresh;
        _logout = logout;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(request.FirstName, request.LastName, request.Email, request.Password);
        var user = await _register.Handle(command, cancellationToken);
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResultDto>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _login.Handle(new LoginCommand(request.Email, request.Password), cancellationToken);
        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResultDto>> Refresh(RefreshRequest request, CancellationToken cancellationToken)
    {
        var result = await _refresh.Handle(new RefreshTokenCommand(request.RefreshToken), cancellationToken);
        return Ok(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request, CancellationToken cancellationToken)
    {
        await _logout.Handle(new LogoutCommand(request.RefreshToken), cancellationToken);
        return NoContent();
    }
}

public record RegisterRequest(string FirstName, string LastName, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record RefreshRequest(string RefreshToken);
