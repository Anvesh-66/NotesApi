using FluentValidation;
using NotesApi.BLL.Dtos;

namespace NotesApi.BLL.Validators;

//only checks the shape of the input, nothing from the db here
public class CreateNoteDtoValidator : AbstractValidator<CreateNoteDto>
{
    public CreateNoteDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        //only checked when sent, null is fine
        RuleFor(x => x.TagId).GreaterThan(0).When(x => x.TagId != null);
    }
}
