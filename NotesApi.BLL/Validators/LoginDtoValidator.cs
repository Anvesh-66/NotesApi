using FluentValidation;
using NotesApi.BLL.Dtos;

namespace NotesApi.BLL.Validators;

//only "not empty", the real check is the password compare in AuthService
public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}
