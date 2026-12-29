namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface ITenantService{
    //super admin
    Task<TenantResponseDto> CreateAsync(CreateTenantDto dto, CancellationToken ct);
    //instructions only, odata finishes them
    IQueryable<TenantSummaryDto> Query();
    Task<TenantSummaryDto> GetByIdAsync(Guid id, CancellationToken ct);
    //async because it first checks the tenant exists (404), the list itself is still left for odata
    Task<IQueryable<NoteResponseDto>> QueryNotesAsync(Guid tenantId, CancellationToken ct);
    Task<IQueryable<CategorySummaryDto>> QueryCategoriesAsync(Guid tenantId, CancellationToken ct);
    Task<IQueryable<UserResponseDto>> QueryUsersAsync(Guid tenantId, CancellationToken ct);

    //my own company (from the jwt)
    Task<TenantSummaryDto> GetMineAsync(CancellationToken ct);
    Task<TenantSummaryDto> UpdateMineAsync(UpdateTenantDto dto, CancellationToken ct);
}
