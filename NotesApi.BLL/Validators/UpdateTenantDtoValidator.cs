using FluentValidation;
using NotesApi.BLL.Dtos;

namespace NotesApi.BLL.Validators;

public class UpdateTenantDtoValidator : AbstractValidator<UpdateTenantDto>
{
    public UpdateTenantDtoValidator()
    {
        //same as the Tenants.Name column
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}
