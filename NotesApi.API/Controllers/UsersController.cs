using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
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

/// <summary>Adds a user to your own company with a first password and a role ("Member" or "Admin"). The user can change the password later.</summary>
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
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}

/// <summary>Lists the users of your own company with their role. Supports OData, e.g. $filter=role eq 'Admin'.</summary>
[HttpGet]
[EnableQuery]
[Authorize(Policy = PermissionNames.UsersManage)]
[ProducesResponseType(typeof(List<UserResponseDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public IQueryable<UserResponseDto> GetAll(){
    return _userService.Query();
}

/// <summary>Gets one user of your own company.</summary>
[HttpGet("{id}")]
[Authorize(Policy = PermissionNames.UsersManage)]
[ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
{
    return Ok(await _userService.GetByIdAsync(id, ct));
}

/// <summary>Deletes a user of your own company. Not yourself, and not someone who still has notes (409).</summary>
[HttpDelete("{id}")]
[Authorize(Policy = PermissionNames.UsersManage)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
{
    await _userService.DeleteAsync(id, ct);
    return NoContent();
}

/// <summary>Changes the role of a user in your own company, e.g. makes a Member an Admin. You cannot change your own role.</summary>
[HttpPut("{id}/role")]
[Authorize(Policy = PermissionNames.UsersManage)]
[ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> AssignRole(Guid id, AssignRoleDto dto, CancellationToken ct)
{
    return Ok(await _userService.AssignRoleAsync(id, dto, ct));
}
}
