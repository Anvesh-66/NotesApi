using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Security;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
//"/tenant" = MY company (from the jwt). "/tenants" (TenantsController) = all companies, super admin only
[ApiController]
[Route("tenant")]
[Authorize]
public class CurrentTenantController : ControllerBase
{
    private readonly ITenantService _tenantService;

public CurrentTenantController(ITenantService tenantService)
{
    _tenantService = tenantService;
}

/// <summary>Your own company: name, created date, number of users.</summary>
[HttpGet]
[ProducesResponseType(typeof(TenantSummaryDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public async Task<IActionResult> Get(CancellationToken ct)
{
    return Ok(await _tenantService.GetMineAsync(ct));
}

/// <summary>Renames your own company.</summary>
//no own permission for this, users.manage = the company admin stuff
[HttpPut]
[Authorize(Policy = PermissionNames.UsersManage)]
[ProducesResponseType(typeof(TenantSummaryDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public async Task<IActionResult> Update(UpdateTenantDto dto, CancellationToken ct)
{
    return Ok(await _tenantService.UpdateMineAsync(dto, ct));
}
}
