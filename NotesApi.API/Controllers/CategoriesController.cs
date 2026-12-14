using Microsoft.AspNetCore.Mvc;
using NotesApi.API.Dtos;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

public CategoriesController(ICategoryService categoryService)
{
    _categoryService = categoryService;
}

//ct is filled by asp.net itself, it fires if the client closes the request. not shown in swagger
[HttpGet]
[ProducesResponseType(typeof(List<CategoryResponseDto>), StatusCodes.Status200OK)]
public async Task<IActionResult> GetAll(CancellationToken ct){
    return Ok(await _categoryService.GetAllAsync(ct));
}

[HttpPost]
[ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Create(CreateCategoryDto dto, CancellationToken ct)
{
    var created = await _categoryService.CreateAsync(dto, ct);
    //there is no GET /categories/{id} so giving the location url directly
    return Created("/categories/" + created.Id, created);
}
[HttpDelete("{id}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete(int id, CancellationToken ct)
{
    //service gives back plain Task, nothing to keep, just wait till its done
    await _categoryService.DeleteAsync(id, ct);
    return NoContent();
}

[HttpGet("summary")]
[ProducesResponseType(typeof(List<CategorySummaryDto>), StatusCodes.Status200OK)]
public async Task<IActionResult> GetSummary(CancellationToken ct){
    return Ok(await _categoryService.GetSummaryAsync(ct));
}
}
