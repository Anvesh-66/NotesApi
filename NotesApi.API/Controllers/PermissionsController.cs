using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Security;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("permissions")]
[Authorize(Policy = PermissionNames.UsersManage)]
public class PermissionsController : ControllerBase
{
    private readonly IRoleService _roleService;

public PermissionsController(IRoleService roleService)
{
    _roleService = roleService;
}

/// <summary>The permissions a company role can get (fixed list, same for every company).</summary>
[HttpGet]
[ProducesResponseType(typeof(List<PermissionResponseDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public async Task<IActionResult> GetAll(CancellationToken ct)
{
    return Ok(await _roleService.GetAssignablePermissionsAsync(ct));
}
}
