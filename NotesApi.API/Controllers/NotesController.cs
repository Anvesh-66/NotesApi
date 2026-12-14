using Microsoft.AspNetCore.Mvc;
using NotesApi.API.Dtos;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("notes")]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

public NotesController(INoteService noteService)
{
    _noteService = noteService;
}

//ct is filled by asp.net itself, it fires if the client closes the request. not shown in swagger
[HttpGet]
[ProducesResponseType(typeof(List<NoteResponseDto>), StatusCodes.Status200OK)]
public async Task<IActionResult> GetAll([FromQuery] int? categoryId, [FromQuery] string? search, CancellationToken ct, [FromQuery] bool includeArchived = false){
    return Ok(await _noteService.GetAllAsync(categoryId, search, includeArchived, ct));

}
[HttpGet("{id}")]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetById(int id, CancellationToken ct)
{
    return Ok(await _noteService.GetByIdAsync(id, ct));
}
[HttpPost]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
public async Task<IActionResult> Create(CreateNoteDto dto, CancellationToken ct)
{
    var created = await _noteService.CreateAsync(dto, ct);
    //action name stays GetById (no Async) so this link still finds it
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}
[HttpPut("{id}")]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
public async Task<IActionResult> Update(int id, UpdateNoteDto dto, CancellationToken ct)
{
    return Ok(await _noteService.UpdateAsync(id, dto, ct));
}
[HttpDelete("{id}")]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete(int id, CancellationToken ct)
{
    await _noteService.DeleteAsync(id, ct);
    return NoContent();
}
}
