namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface ICategoryService{
    Task<List<CategoryResponseDto>> GetAllAsync(CancellationToken ct);
    //instructions only (IQueryable), odata finishes them, so no Task and no ct
    IQueryable<CategoryResponseDto> Query();
    IQueryable<CategorySummaryDto> QuerySummary();
    Task<CategoryResponseDto> GetByIdAsync(Guid id, CancellationToken ct);
    Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct);
    Task<CategoryResponseDto> UpdateAsync(Guid id, UpdateCategoryDto dto, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);//Task with no <T> = returns nothing, but can still be awaited
    Task<List<CategorySummaryDto>> GetSummaryAsync(CancellationToken ct);
}
