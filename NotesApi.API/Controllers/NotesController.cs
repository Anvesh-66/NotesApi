using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Security;
using NotesApi.BLL.Services;

namespace NotesApi.API.Controllers;
[ApiController]
[Route("notes")]
//every endpoint here needs a valid token, else 401 before the action runs
[Authorize]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;

public NotesController(INoteService noteService)
{
    _noteService = noteService;
}

//returns the unsent query, [EnableQuery] adds the client's $filter/$orderby/$top... from the url, then it runs as one sql
[HttpGet]
[EnableQuery]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(List<NoteResponseDto>), StatusCodes.Status200OK)]
public IQueryable<NoteResponseDto> GetAll(){
    return _noteService.Query();
}
[HttpGet("{id}")]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetById(int id, CancellationToken ct)
{
    return Ok(await _noteService.GetByIdAsync(id, ct));
}
[HttpPost]
[Authorize(Policy = PermissionNames.NotesCreate)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
public async Task<IActionResult> Create(CreateNoteDto dto, CancellationToken ct)
{
    var created = await _noteService.CreateAsync(dto, ct);
    //action name stays GetById (no Async) so this link still finds it
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
}
[HttpPut("{id}")]
[Authorize(Policy = PermissionNames.NotesCreate)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Update(int id, UpdateNoteDto dto, CancellationToken ct)
{
    return Ok(await _noteService.UpdateAsync(id, dto, ct));
}
[HttpDelete("{id}")]
[Authorize(Policy = PermissionNames.NotesCreate)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete(int id, CancellationToken ct)
{
    await _noteService.DeleteAsync(id, ct);
    return NoContent();
}
}
