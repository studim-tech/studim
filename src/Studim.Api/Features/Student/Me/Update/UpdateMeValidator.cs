using FluentValidation;

namespace Studim.Api.Features.Student.Me.Update;

public class UpdateMeValidator : AbstractValidator<UpdateMeStudentRequest>
{
    public UpdateMeValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
                .WithMessage("First name must be provided.")
            .MaximumLength(50)
                .WithMessage("First name must not exceed 50 characters.")
            .When(x => x.FirstName is not null);

        RuleFor(x => x.LastName)
            .NotEmpty()
                .WithMessage("Last name must be provided.")
            .MaximumLength(50)
                .WithMessage("Last name must not exceed 50 characters.")
            .When(x => x.LastName is not null);
    }
}