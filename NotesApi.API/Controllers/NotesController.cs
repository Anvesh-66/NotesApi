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

/// <summary>Lists your company's notes, newest first. Archived notes are hidden unless includeArchived=true. Supports OData ($filter, $orderby, $top, $skip, $select, $count).</summary>
/// <param name="includeArchived">true = archived notes are included too</param>
//returns the unsent query, [EnableQuery] adds the client's $filter/$orderby/$top... from the url, then it runs as one sql
[HttpGet]
[EnableQuery]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(List<NoteResponseDto>), StatusCodes.Status200OK)]
//?includeArchived=true to see archived ones too, not sent = false = only active notes
public IQueryable<NoteResponseDto> GetAll(bool includeArchived = false){
    return _noteService.Query(includeArchived);
}
/// <summary>How many notes your company created per month (archived ones included). Months with no notes are left out.</summary>
[HttpGet("stats/monthly")]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(List<NoteMonthlyStatDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
public async Task<IActionResult> GetMonthlyStats(CancellationToken ct)
{
    return Ok(await _noteService.GetMonthlyStatsAsync(ct));
}

/// <summary>Gets one note by id (only from your own company).</summary>
[HttpGet("{id}")]
[Authorize(Policy = PermissionNames.NotesView)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
{
    return Ok(await _noteService.GetByIdAsync(id, ct));
}
/// <summary>Creates a note in one of your categories, optionally with a tag. You become its author.</summary>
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
/// <summary>Replaces title, content, category and tag of a note (tagId null removes the tag). Send the rowVersion from GET; 409 if someone saved in between. Only your own notes unless you have notes.edit.any.</summary>
[HttpPut("{id}")]
[Authorize(Policy = PermissionNames.NotesCreate)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
public async Task<IActionResult> Update(Guid id, UpdateNoteDto dto, CancellationToken ct)
{
    return Ok(await _noteService.UpdateAsync(id, dto, ct));
}
/// <summary>Deletes a note. Only your own notes unless you have notes.edit.any.</summary>
[HttpDelete("{id}")]
[Authorize(Policy = PermissionNames.NotesCreate)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
{
    await _noteService.DeleteAsync(id, ct);
    return NoContent();
}
/// <summary>Archives a note (hidden from the default list). Needs notes.archive, and the note must be yours unless you have notes.edit.any.</summary>
//two checks: the policy (do you have notes.archive) and the service (is it your note)
[HttpPost("{id}/archive")]
[Authorize(Policy = PermissionNames.NotesArchive)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
public async  Task<IActionResult> Archive(Guid id,CancellationToken ct)
    {
      return Ok( await _noteService.ArchiveAsync(id,ct));
      
    }
/// <summary>Brings an archived note back. Same rules as archive.</summary>
[HttpPost("{id}/unarchive")]
[Authorize(Policy = PermissionNames.NotesArchive)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(NoteResponseDto), StatusCodes.Status200OK)]
public async  Task<IActionResult> Unarchive(Guid id,CancellationToken ct)
    {
      return Ok( await _noteService.UnarchiveAsync(id,ct));
      
    }
}
