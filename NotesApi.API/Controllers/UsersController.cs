using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Security;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

public UsersController(IUserService userService)
{
    _userService = userService;
}

/// <summary>Adds a user with the given role to your own company.</summary>
[HttpPost]
[Authorize(Policy = PermissionNames.UsersManage)]
[ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Create(CreateUserDto dto, CancellationToken ct)
{
    var created = await _userService.CreateAsync(dto, ct);
    //there is no GET /users/{id} so giving the location url directly
    return Created("/users/" + created.Id, created);
}
}
