using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Services;
using NotesApi.BLL.Tenancy;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUser _currentUser;

public AuthController(IAuthService authService, ICurrentUser currentUser)
{
    _authService = authService;
    _currentUser = currentUser;
}

/// <summary>Creates a new company with you as its admin and returns a token.</summary>
[HttpPost("register")]
[ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Register(RegisterDto dto, CancellationToken ct)
{
    return Ok(await _authService.RegisterAsync(dto, ct));
}

/// <summary>Checks email and password and returns a token.</summary>
[HttpPost("login")]
[ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public async Task<IActionResult> Login(LoginDto dto, CancellationToken ct)
{
    return Ok(await _authService.LoginAsync(dto, ct));
}

/// <summary>Shows what the server read from your token (test endpoint).</summary>
//[Authorize] = no valid token -> 401 before this code even runs
[Authorize]
[HttpGet("me")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public IActionResult Me()
{
    //same ICurrentUser the services and dbcontext use
    return Ok(new
    {
        userId = _currentUser.UserId,
        tenantId = _currentUser.TenantId
    });
}
}
