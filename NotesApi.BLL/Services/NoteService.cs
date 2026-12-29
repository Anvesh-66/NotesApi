namespace NotesApi.BLL.Services;
using NotesApi.BLL.Settings;
using NotesApi.DAL.Entities;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Exceptions;
using NotesApi.BLL.Tenancy;
using NotesApi.BLL.Security;
using NotesApi.DAL.Repositories;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Mapster;
using FluentValidation;
public class NoteService : INoteService{
    private readonly INoteRepository _noteRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITagRepository _tagRepository;
    private readonly int _maxNotes;
    private readonly IValidator<CreateNoteDto> _createValidator;
    private readonly IValidator<UpdateNoteDto> _updateValidator;
    private readonly ICurrentUser _currentUser;
    private readonly IPermissionService _permissionService;

    public NoteService(INoteRepository noteRepository, ICategoryRepository categoryRepository, ITagRepository tagRepository, IOptions<NoteSettings> options, IValidator<CreateNoteDto> createValidator, IValidator<UpdateNoteDto> updateValidator, ICurrentUser currentUser, IPermissionService permissionService){
        _noteRepository = noteRepository;
        _categoryRepository = categoryRepository;
        _tagRepository = tagRepository;
        _maxNotes = options.Value.MaxNotes;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _currentUser = currentUser;
        _permissionService = permissionService;
    }

    public async Task<List<NoteResponseDto>> GetAllAsync(Guid? categoryId, string? search, bool includeArchived, CancellationToken ct){
        //blank search = no search, spaces around the word are cut off
        string? keyword = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        //filter, sort and mapping (CategoryName join too) all happen in one sql query now
        return await _noteRepository.GetListAsync<NoteResponseDto>(categoryId, keyword, includeArchived, ct);
    }

    //notes shaped as NoteResponseDto (mapster), NOT run yet, the controller hands it to odata
    public IQueryable<NoteResponseDto> Query(bool includeArchived){
        return _noteRepository.Query<NoteResponseDto>(includeArchived);
    }

    public async Task<NoteResponseDto> GetByIdAsync(Guid id, CancellationToken ct){
        return await GetResponseAsync(id, ct);
    }

 public async Task<NoteResponseDto> CreateAsync(CreateNoteDto dto, CancellationToken ct){
        //input checks (required, length) live in CreateNoteDtoValidator, throws FluentValidation.ValidationException if bad
        await _createValidator.ValidateAndThrowAsync(dto, ct);
        if (dto.Content == null)
        {
            dto.Content = "";
        }
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category == null)
        {
            throw new BusinessRuleException("Category with id " + dto.CategoryId + " does not exist.");
        }
        await EnsureTagExistsAsync(dto.TagId, ct);
        //same limit as assignment 1, value comes from appsettings
        //COUNT runs in sql, before this every note was loaded just to read .Count
        if (await _noteRepository.CountAsync(ct) >= _maxNotes)
        {
            throw new BusinessRuleException("Maximum number of notes reached.");
        }

        //dto -> new Note, only Title/Content/CategoryId/TagId get copied (MappingConfig ignores the ids)
        var note = dto.Adapt<Note>();
        //utc in the db, the client turns it into its own local time
        note.CreatedAt = DateTime.UtcNow;
        note.UpdatedAt = note.CreatedAt;
        //who wrote it comes from the jwt, never from the body
        //TenantId is not set here, AppDbContext.SaveChanges stamps it
        note.CreatedByUserId = _currentUser.UserId ?? throw new UnauthorizedException("You are not logged in.");
        var created = await _noteRepository.AddAsync(note, ct);
        //read it back as dto so CategoryName and TagName come from sql
        return await GetResponseAsync(created.Id, ct);
    }

    public async Task<NoteResponseDto> UpdateAsync(Guid id, UpdateNoteDto dto, CancellationToken ct){
        await _updateValidator.ValidateAndThrowAsync(dto, ct);
        var note = await FindNoteAsync(id, ct);
        //404 above if it is not in my company, 403 here if it is not mine
        await EnsureCanChangeAsync(note, ct);
        if (dto.Content == null)
        {
            dto.Content = "";
        }
        //category must exist before the note is moved to it
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category == null)
        {
            throw new BusinessRuleException("Category with id " + dto.CategoryId + " does not exist.");
        }
        await EnsureTagExistsAsync(dto.TagId, ct);

        //copies Title, Content, CategoryId, TagId and the client's RowVersion ONTO the note we already loaded
        //IsArchived is not in the dto anymore so it stays as it is
        dto.Adapt(note);
        note.UpdatedAt = DateTime.UtcNow;
        try
        {
            await _noteRepository.UpdateAsync(note, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            //0 rows updated = rowversion did not match = someone saved after this client loaded the note
            throw new ConflictException("This note was changed by someone else. Reload it and try again.");
        }
        //read back so the client gets the NEW rowversion for its next save
        return await GetResponseAsync(id, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct){
        //load it first so we know who wrote it, 404 if not found / other company
        var note = await FindNoteAsync(id, ct);
        await EnsureCanChangeAsync(note, ct);
        var deleted = await _noteRepository.DeleteAsync(id, ct);
        if (!deleted)
        {
            throw new NotFoundException("Note with id " + id + " was not found.");
        }
    }

    public async Task<NoteResponseDto> ArchiveAsync(Guid id, CancellationToken ct){
        return await SetArchivedAsync(id, true, ct);
    }
    public async Task<NoteResponseDto> UnarchiveAsync(Guid id, CancellationToken ct){
        return await SetArchivedAsync(id, false, ct);
    }

    //counting happens in sql, here the rows only get copied into the dto
    public async Task<List<NoteMonthlyStatDto>> GetMonthlyStatsAsync(CancellationToken ct){
        var rows = await _noteRepository.CountPerMonthAsync(ct);
        return rows.Adapt<List<NoteMonthlyStatDto>>();
    }

    //private helpers call the repository too, so they have to be async as well
    private async Task<NoteResponseDto> SetArchivedAsync(Guid id, bool isArchived, CancellationToken ct){
        var note = await FindNoteAsync(id, ct);
        await EnsureCanChangeAsync(note, ct);
        note.IsArchived = isArchived;
        note.UpdatedAt = DateTime.UtcNow;
        await _noteRepository.UpdateAsync(note, ct);
        return await GetResponseAsync(id, ct);
    }

    //resource based check: the policy on the endpoint only knows "can edit notes",
    //only here we have the note itself and can see WHO wrote it
    private async Task EnsureCanChangeAsync(Note note, CancellationToken ct){
        //my own note, always fine
        if (note.CreatedByUserId == _currentUser.UserId)
        {
            return;
        }
        //someone else's note, only if one of my roles has notes.edit.any (from the db, per tenant)
        if (await _permissionService.HasPermissionAsync(PermissionNames.NotesEditAny, ct))
        {
            return;
        }
        throw new ForbiddenException("You can only change your own notes.");
    }

    //no tag sent = fine, a tag id that is not in the table = 400
    private async Task EnsureTagExistsAsync(Guid? tagId, CancellationToken ct){
        if (tagId != null && !await _tagRepository.ExistsAsync(tagId.Value, ct))
        {
            throw new BusinessRuleException("Tag with id " + tagId + " does not exist.");
        }
    }

    private async Task<Note> FindNoteAsync(Guid id, CancellationToken ct){
        var note = await _noteRepository.GetByIdAsync(id, ct);
        if (note == null)
        {
            throw new NotFoundException("Note with id " + id + " was not found.");
        }
        return note;
    }

    //one sql with the category/tag join gives the finished dto, 404 if the id is not there
    private async Task<NoteResponseDto> GetResponseAsync(Guid id, CancellationToken ct){
        var dto = await _noteRepository.GetByIdAsync<NoteResponseDto>(id, ct);
        if (dto == null)
        {
            throw new NotFoundException("Note with id " + id + " was not found.");
        }
        return dto;
    }
}
