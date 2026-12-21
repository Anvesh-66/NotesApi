namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Exceptions;
using NotesApi.DAL.Entities;
using NotesApi.DAL.Repositories;
using Mapster;
using FluentValidation;

public class CategoryService : ICategoryService{
    private readonly ICategoryRepository _categoryRepository;
    private readonly INoteRepository _noteRepository;
    private readonly IValidator<CreateCategoryDto> _createValidator;

    public CategoryService(ICategoryRepository categoryRepository, INoteRepository noteRepository, IValidator<CreateCategoryDto> createValidator){
        _categoryRepository = categoryRepository;
        _noteRepository = noteRepository;
        _createValidator = createValidator;
    }

    //ct is not made here, it comes from the controller and just gets passed down
    public async Task<List<CategoryResponseDto>> GetAllAsync(CancellationToken ct){
        //list -> ProjectToType in the repository, sql only selects Id and Name
        return await _categoryRepository.GetAllAsync<CategoryResponseDto>(ct);
    }

    //categories shaped as CategoryResponseDto, NOT run yet, the controller hands it to odata
    public IQueryable<CategoryResponseDto> Query(){
        return _categoryRepository.Query<CategoryResponseDto>();
    }

    //same slip but in the summary shape, NoteCount = Notes.Count rule becomes a COUNT in the sql
    public IQueryable<CategorySummaryDto> QuerySummary(){
        return _categoryRepository.Query<CategorySummaryDto>();
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct){
        await _createValidator.ValidateAndThrowAsync(dto, ct);
        dto.Name = dto.Name.Trim();

        //"work" and "Work" should be treated as same name
        foreach (var existing in await _categoryRepository.GetAllAsync(ct))
        {
            if (existing.Name.ToLower() == dto.Name.ToLower())
            {
                throw new ConflictException("Category " + dto.Name + " already exists.");
            }
        }

        var category = dto.Adapt<Category>();
        category.CreatedAt = DateTime.Now;
        //TenantId is not set here, AppDbContext.SaveChanges stamps it from the jwt
        var created = await _categoryRepository.AddAsync(category, ct);
        //created is already in memory with Id and Name, nothing to join, so Adapt is enough
        return created.Adapt<CategoryResponseDto>();
    }

    //returned void before, so now just Task
    public async Task DeleteAsync(int id, CancellationToken ct){
        var category = await _categoryRepository.GetByIdAsync(id, ct);
        if (category == null)
        {
            throw new NotFoundException("Category with id " + id + " was not found.");
        }
        //cannot delete if notes are still using this category
        var notes = await _noteRepository.GetByCategoryIdAsync(id, ct);
        if (notes.Count > 0)
        {
            throw new BusinessRuleException("Category still has notes, so it cannot be deleted.");
        }
        await _categoryRepository.DeleteAsync(id, ct);
    }

    public async Task<List<CategorySummaryDto>> GetSummaryAsync(CancellationToken ct){
        //NoteCount = Notes.Count rule in MappingConfig, sql does the counting, no notes are loaded
        return await _categoryRepository.GetAllAsync<CategorySummaryDto>(ct);
    }
}
