namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;
using NotesApi.BLL.Mappers;
using NotesApi.BLL.Exceptions;
using NotesApi.DAL.Repositories;
public class CategoryService : ICategoryService{
    private readonly ICategoryRepository _categoryRepository;
    private readonly INoteRepository _noteRepository;

    public CategoryService(ICategoryRepository categoryRepository, INoteRepository noteRepository){
        _categoryRepository = categoryRepository;
        _noteRepository = noteRepository;
    }

    //ct is not made here, it comes from the controller and just gets passed down
    public async Task<List<CategoryResponseDto>> GetAllAsync(CancellationToken ct){
        var result = new List<CategoryResponseDto>();
        foreach (var category in await _categoryRepository.GetAllAsync(ct))
        {
            result.Add(DtoMapper.ToCategoryResponse(category));
        }
        return result;
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct){
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ValidationException("Category name is required.");
        }
        dto.Name = dto.Name.Trim();

        //"work" and "Work" should be treated as same name
        foreach (var existing in await _categoryRepository.GetAllAsync(ct))
        {
            if (existing.Name.ToLower() == dto.Name.ToLower())
            {
                throw new ConflictException("Category " + dto.Name + " already exists.");
            }
        }

        var category = DtoMapper.ToCategory(dto);
        category.CreatedAt = DateTime.Now;
        category.TenantId = 1;//temp till jwt (assignment 8), seeded tenant
        var created = await _categoryRepository.AddAsync(category, ct);
        return DtoMapper.ToCategoryResponse(created);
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
            throw new ValidationException("Category still has notes, so it cannot be deleted.");
        }
        await _categoryRepository.DeleteAsync(id, ct);
    }

    public async Task<List<CategorySummaryDto>> GetSummaryAsync(CancellationToken ct){
        //key = category id, value = how many notes are in it
        var counts = new Dictionary<int, int>();
        foreach (var note in await _noteRepository.GetAllAsync(ct))
        {
            if (counts.ContainsKey(note.CategoryId))
            {
                counts[note.CategoryId]++;
            }
            else
            {
                counts[note.CategoryId] = 1;
            }
        }

        var result = new List<CategorySummaryDto>();
        foreach (var category in await _categoryRepository.GetAllAsync(ct))
        {
            int count = 0;
            if (counts.ContainsKey(category.Id))
            {
                count = counts[category.Id];
            }
            result.Add(DtoMapper.ToCategorySummary(category, count));
        }
        return result;
    }
}
