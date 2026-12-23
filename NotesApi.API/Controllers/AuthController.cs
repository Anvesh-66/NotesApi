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

//no register: super admin makes companies (POST /tenants), company admins make users (POST /users)

/// <summary>Checks email and password and returns a token.</summary>
[HttpPost("login")]
[ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public async Task<IActionResult> Login(LoginDto dto, CancellationToken ct)
{
    return Ok(await _authService.LoginAsync(dto, ct));
}

/// <summary>Changes your own password. The current password is needed too.</summary>
[Authorize]
[HttpPut("password")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public async Task<IActionResult> ChangePassword(ChangePasswordDto dto, CancellationToken ct)
{
    await _authService.ChangePasswordAsync(dto, ct);
    return NoContent();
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
