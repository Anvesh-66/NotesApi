using FluentValidation;
using NotesApi.BLL.Dtos;

namespace NotesApi.BLL.Validators;

public class UpdateNoteDtoValidator : AbstractValidator<UpdateNoteDto>
{
    public UpdateNoteDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        //without the version we cant tell if someone else saved in between
        RuleFor(x => x.RowVersion).NotEmpty().WithMessage("RowVersion is required. Get the note first and send its rowVersion back.");
    }
}
