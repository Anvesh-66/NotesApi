using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Security;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("tenants")]
//whole controller is super admin only, a company admin gets 403 here
[Authorize(Policy = PermissionNames.TenantsManage)]
public class TenantsController : ControllerBase
{
    private readonly ITenantService _tenantService;

public TenantsController(ITenantService tenantService)
{
    _tenantService = tenantService;
}

/// <summary>Creates a company and its first admin (super admin only). The admin logs in with the given password and can change it later.</summary>
[HttpPost]
[ProducesResponseType(typeof(TenantResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Create(CreateTenantDto dto, CancellationToken ct)
{
    var created = await _tenantService.CreateAsync(dto, ct);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}

/// <summary>One company with its number of users (super admin only).</summary>
[HttpGet("{id}")]
[ProducesResponseType(typeof(TenantSummaryDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
{
    return Ok(await _tenantService.GetByIdAsync(id, ct));
}

/// <summary>All categories of one company with their note counts (super admin only, read only). Supports OData.</summary>
[HttpGet("{id}/categories")]
[EnableQuery]
[ProducesResponseType(typeof(List<CategorySummaryDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetCategories(Guid id, CancellationToken ct)
{
    return Ok(await _tenantService.QueryCategoriesAsync(id, ct));
}

/// <summary>Lists all companies with their number of users (super admin only). Supports OData, e.g. $filter=contains(name,'alpha').</summary>
[HttpGet]
[EnableQuery]
[ProducesResponseType(typeof(List<TenantSummaryDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public IQueryable<TenantSummaryDto> GetAll(){
    return _tenantService.Query();
}

/// <summary>All notes of one company, archived ones included (super admin only, read only). Supports OData, e.g. $filter=isArchived eq false.</summary>
//Ok(query) still works with [EnableQuery], odata adds the client's $filter etc. before it runs
[HttpGet("{id}/notes")]
[EnableQuery]
[ProducesResponseType(typeof(List<NoteResponseDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetNotes(Guid id, CancellationToken ct)
{
    return Ok(await _tenantService.QueryNotesAsync(id, ct));
}

/// <summary>All users of one company with their role (super admin only). Supports OData, e.g. $filter=role eq 'Admin'.</summary>
[HttpGet("{id}/users")]
[EnableQuery]
[ProducesResponseType(typeof(List<UserResponseDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetUsers(Guid id, CancellationToken ct)
{
    return Ok(await _tenantService.QueryUsersAsync(id, ct));
}
}
