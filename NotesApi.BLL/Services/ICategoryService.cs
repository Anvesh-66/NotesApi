namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface ICategoryService{
    Task<List<CategoryResponseDto>> GetAllAsync(CancellationToken ct);
    Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);//Task with no <T> = returns nothing, but can still be awaited
    Task<List<CategorySummaryDto>> GetSummaryAsync(CancellationToken ct);
}
