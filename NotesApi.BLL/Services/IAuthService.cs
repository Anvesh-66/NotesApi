namespace NotesApi.BLL.Services;
using NotesApi.BLL.Dtos;

//no register anymore, accounts are made by the one above (super admin -> company admin -> users)
public interface IAuthService{
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct);
    Task ChangePasswordAsync(ChangePasswordDto dto, CancellationToken ct);
}
