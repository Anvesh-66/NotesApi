namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

//everything here is inside MY company (tenant from the jwt)
public interface IUserService{
    //instructions only, odata finishes them
    IQueryable<UserResponseDto> Query();
    Task<UserResponseDto> GetByIdAsync(Guid id, CancellationToken ct);
    Task<UserResponseDto> CreateAsync(CreateUserDto dto, CancellationToken ct);
    Task<UserResponseDto> AssignRoleAsync(Guid userId, AssignRoleDto dto, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
