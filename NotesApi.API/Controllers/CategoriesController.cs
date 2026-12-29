using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Security;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("categories")]
//every endpoint here needs a valid token, else 401 before the action runs
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

public CategoriesController(ICategoryService categoryService)
{
    _categoryService = categoryService;
}

/// <summary>Lists your company's categories. Supports OData ($filter, $orderby, $top, $skip, $select, $count).</summary>
//returns the unsent query, [EnableQuery] adds the client's $filter/$orderby/$top... from the url, then it runs as one sql
[HttpGet]
[EnableQuery]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(List<CategoryResponseDto>), StatusCodes.Status200OK)]
public IQueryable<CategoryResponseDto> GetAll(){
    return _categoryService.Query();
}

/// <summary>Creates a category. 409 if your company already has one with that name (case ignored).</summary>
[HttpPost]
[Authorize(Policy = PermissionNames.CategoriesManage)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Create(CreateCategoryDto dto, CancellationToken ct)
{
    var created = await _categoryService.CreateAsync(dto, ct);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}

/// <summary>Gets one category by id (only from your own company).</summary>
[HttpGet("{id}")]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
{
    return Ok(await _categoryService.GetByIdAsync(id, ct));
}

/// <summary>Renames a category. 409 if your company already has another one with that name (case ignored).</summary>
[HttpPut("{id}")]
[Authorize(Policy = PermissionNames.CategoriesManage)]
[ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Update(Guid id, UpdateCategoryDto dto, CancellationToken ct)
{
    return Ok(await _categoryService.UpdateAsync(id, dto, ct));
}
/// <summary>Deletes a category. 400 if it still has notes.</summary>
[HttpDelete("{id}")]
[Authorize(Policy = PermissionNames.CategoriesManage)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
{
    //service gives back plain Task, nothing to keep, just wait till its done
    await _categoryService.DeleteAsync(id, ct);
    return NoContent();
}

/// <summary>Each category with its number of notes. Supports OData, e.g. $filter=noteCount gt 0.</summary>
//same idea, so the client can also filter/sort the counts, e.g. $filter=NoteCount gt 0
[HttpGet("summary")]
[EnableQuery]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(List<CategorySummaryDto>), StatusCodes.Status200OK)]
public IQueryable<CategorySummaryDto> GetSummary(){
    return _categoryService.QuerySummary();
}
}
