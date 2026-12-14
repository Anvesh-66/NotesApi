namespace NotesApi.BLL.Services;
using NotesApi.BLL.Settings;
using NotesApi.DAL.Entities;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Mappers;
using NotesApi.BLL.Exceptions;
using NotesApi.DAL.Repositories;
using Microsoft.Extensions.Options;
public class NoteService : INoteService{
    private readonly INoteRepository _noteRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly int _maxNotes;

    public NoteService(INoteRepository noteRepository, ICategoryRepository categoryRepository, IOptions<NoteSettings> options){
        _noteRepository = noteRepository;
        _categoryRepository = categoryRepository;
        _maxNotes = options.Value.MaxNotes;
    }

    public async Task<List<NoteResponseDto>> GetAllAsync(int? categoryId, string? search, bool includeArchived, CancellationToken ct){
        List<Note> notes;
        if (!string.IsNullOrWhiteSpace(search))
        {
            notes = await _noteRepository.SearchAsync(search.Trim(), ct);
        }
        else if (categoryId != null)
        {
            notes = await _noteRepository.GetByCategoryIdAsync(categoryId.Value, ct);
        }
        else
        {
            notes = await _noteRepository.GetAllAsync(ct);
        }

        //search and categoryId can come together, and archived ones are hidden by default
        //this Where is on a List already in memory, not on the db, so no async here
        var filtered = notes
            .Where(notes => includeArchived || !notes.IsArchived)
            .Where(note => categoryId == null || note.CategoryId == categoryId.Value)
            .ToList();

        filtered.Sort(CompareNewestFirst);

        //getting all category names once instead of asking repository for every note
        var categories = await _categoryRepository.GetAllAsync(ct);
        var categoryNames = categories.ToDictionary(category => category.Id, category => category.Name);
        var result = new List<NoteResponseDto>();
        foreach (var note in filtered)
        {
            string name = "";
            if (categoryNames.ContainsKey(note.CategoryId))
            {
                name = categoryNames[note.CategoryId];
            }
            result.Add(DtoMapper.ToNoteResponse(note, name));
        }
        return result;
    }

    public async Task<NoteResponseDto> GetByIdAsync(int id, CancellationToken ct){
        var note = await FindNoteAsync(id, ct);
        return await ToResponseAsync(note, ct);
    }

 public async Task<NoteResponseDto> CreateAsync(CreateNoteDto dto, CancellationToken ct){
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            throw new ValidationException("Title is required.");
        }
        if (dto.Content == null)
        {
            dto.Content = "";
        }
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category == null)
        {
            throw new ValidationException("Category with id " + dto.CategoryId + " does not exist.");
        }
        //same limit as assignment 1, value comes from appsettings
        var allNotes = await _noteRepository.GetAllAsync(ct);
        if (allNotes.Count >= _maxNotes)
        {
            throw new ValidationException("Maximum number of notes reached.");
        }

        var note = DtoMapper.ToNote(dto);
        note.CreatedAt = DateTime.Now;
        note.UpdatedAt = note.CreatedAt;
        //temp till jwt (assignment 8), seeded tenant and user
        note.TenantId = 1;
        note.CreatedByUserId = 1;
        var created = await _noteRepository.AddAsync(note, ct);
        return DtoMapper.ToNoteResponse(created, category.Name);
    }

    public async Task<NoteResponseDto> UpdateAsync(int id, UpdateNoteDto dto, CancellationToken ct){
        var note = await FindNoteAsync(id, ct);
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            throw new ValidationException("Title is required.");
        }
        if (dto.Content == null)
        {
            dto.Content = "";
        }
        //category must exist before the note is moved to it
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category == null)
        {
            throw new ValidationException("Category with id " + dto.CategoryId + " does not exist.");
        }

        note.Title = dto.Title;
        note.Content = dto.Content;
        note.CategoryId = dto.CategoryId;
        note.IsArchived = dto.IsArchived;
        note.UpdatedAt = DateTime.Now;
        await _noteRepository.UpdateAsync(note, ct);
        return DtoMapper.ToNoteResponse(note, category.Name);
    }

    public async Task DeleteAsync(int id, CancellationToken ct){
        var deleted = await _noteRepository.DeleteAsync(id, ct);
        if (!deleted)
        {
            throw new NotFoundException("Note with id " + id + " was not found.");
        }
    }

    public async Task<NoteResponseDto> ArchiveAsync(int id, CancellationToken ct){
        return await SetArchivedAsync(id, true, ct);
    }
    public async Task<NoteResponseDto> UnarchiveAsync(int id, CancellationToken ct){
        return await SetArchivedAsync(id, false, ct);
    }

    //private helpers call the repository too, so they have to be async as well
    private async Task<NoteResponseDto> SetArchivedAsync(int id, bool isArchived, CancellationToken ct){
        var note = await FindNoteAsync(id, ct);
        note.IsArchived = isArchived;
        note.UpdatedAt = DateTime.Now;
        await _noteRepository.UpdateAsync(note, ct);
        return await ToResponseAsync(note, ct);
    }

    private async Task<Note> FindNoteAsync(int id, CancellationToken ct){
        var note = await _noteRepository.GetByIdAsync(id, ct);
        if (note == null)
        {
            throw new NotFoundException("Note with id " + id + " was not found.");
        }
        return note;
    }

    private async Task<NoteResponseDto> ToResponseAsync(Note note, CancellationToken ct){
        string name = "";
        var category = await _categoryRepository.GetByIdAsync(note.CategoryId, ct);
        if (category != null)
        {
            name = category.Name;
        }
        return DtoMapper.ToNoteResponse(note, name);
    }

    //for List.Sort, b before a gives newest first. no db here so it stays normal
    private static int CompareNewestFirst(Note a, Note b){
        int result = b.CreatedAt.CompareTo(a.CreatedAt);
        if (result == 0)
        {
            result = b.Id.CompareTo(a.Id);
        }
        return result;
    }
}
