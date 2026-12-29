using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Security;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("roles")]
//no own permission for roles, users.manage = the company admin stuff
[Authorize(Policy = PermissionNames.UsersManage)]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

public RolesController(IRoleService roleService)
{
    _roleService = roleService;
}

/// <summary>Your company's roles, each with its permission names.</summary>
[HttpGet]
[ProducesResponseType(typeof(List<RoleResponseDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public async Task<IActionResult> GetAll(CancellationToken ct)
{
    return Ok(await _roleService.GetAllAsync(ct));
}

/// <summary>Creates a role in your company with no permissions. Add them with POST /roles/{id}/permissions/{permissionId}, then give the role to users with PUT /users/{id}/role.</summary>
[HttpPost]
[ProducesResponseType(typeof(RoleResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Create(CreateRoleDto dto, CancellationToken ct)
{
    var created = await _roleService.CreateAsync(dto, ct);
    //there is no GET /roles/{id}, the list has them all
    return Created("/roles", created);
}

/// <summary>Gives a permission to one of your company's roles (ids from GET /permissions). Works on the users' very next request.</summary>
[HttpPost("{id}/permissions/{permissionId}")]
[ProducesResponseType(typeof(RoleResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> AddPermission(Guid id, Guid permissionId, CancellationToken ct)
{
    return Ok(await _roleService.AddPermissionAsync(id, permissionId, ct));
}

/// <summary>Takes a permission away from one of your company's roles. Not from your own role.</summary>
[HttpDelete("{id}/permissions/{permissionId}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> RemovePermission(Guid id, Guid permissionId, CancellationToken ct)
{
    await _roleService.RemovePermissionAsync(id, permissionId, ct);
    return NoContent();
}
}
