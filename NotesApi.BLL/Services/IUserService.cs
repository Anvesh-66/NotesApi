namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

//everything here is inside MY company (tenant from the jwt)
public interface IUserService{
    //instructions only, odata finishes them
    IQueryable<UserResponseDto> Query();
    Task<UserResponseDto> GetByIdAsync(int id, CancellationToken ct);
    Task<UserResponseDto> CreateAsync(CreateUserDto dto, CancellationToken ct);
    Task<UserResponseDto> AssignRoleAsync(int userId, AssignRoleDto dto, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
