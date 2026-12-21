namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface IUserService{
    Task<UserResponseDto> CreateAsync(CreateUserDto dto, CancellationToken ct);
}
