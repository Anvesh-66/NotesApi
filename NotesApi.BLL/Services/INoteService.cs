namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface INoteService{
    Task<List<NoteResponseDto>> GetAllAsync(int? categoryId, string? search, bool includeArchived, CancellationToken ct);
    //instructions only (IQueryable), odata finishes them, so no Task and no ct here
    IQueryable<NoteResponseDto> Query(bool includeArchived);
    Task<NoteResponseDto> GetByIdAsync(int id, CancellationToken ct);
    Task<NoteResponseDto> CreateAsync(CreateNoteDto dto, CancellationToken ct);
    Task<NoteResponseDto> UpdateAsync(int id, UpdateNoteDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
    Task<NoteResponseDto> ArchiveAsync(int id, CancellationToken ct);
    Task<NoteResponseDto> UnarchiveAsync(int id, CancellationToken ct);
    Task<List<NoteMonthlyStatDto>> GetMonthlyStatsAsync(CancellationToken ct);
}
