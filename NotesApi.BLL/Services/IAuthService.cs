namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

public interface IAuthService{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct);
}
