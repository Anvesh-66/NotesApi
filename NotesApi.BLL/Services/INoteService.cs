namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface INoteService{
    Task<List<NoteResponseDto>> GetAllAsync(Guid? categoryId, string? search, bool includeArchived, CancellationToken ct);
    //instructions only (IQueryable), odata finishes them, so no Task and no ct here
    IQueryable<NoteResponseDto> Query(bool includeArchived);
    Task<NoteResponseDto> GetByIdAsync(Guid id, CancellationToken ct);
    Task<NoteResponseDto> CreateAsync(CreateNoteDto dto, CancellationToken ct);
    Task<NoteResponseDto> UpdateAsync(Guid id, UpdateNoteDto dto, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task<NoteResponseDto> ArchiveAsync(Guid id, CancellationToken ct);
    Task<NoteResponseDto> UnarchiveAsync(Guid id, CancellationToken ct);
    Task<List<NoteMonthlyStatDto>> GetMonthlyStatsAsync(CancellationToken ct);
}
