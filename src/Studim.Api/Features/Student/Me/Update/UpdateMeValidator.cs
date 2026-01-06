using FluentValidation;

namespace Studim.Api.Features.Student.Me.Update;

public class UpdateMeValidator : AbstractValidator<UpdateMeStudentRequest>
{
    public UpdateMeValidator()
    {
        RuleFor(x => x.FirstName)
            .MaximumLength(50)
                .WithMessage("First name must not exceed 50 characters.");

        RuleFor(x => x.LastName)
            .MaximumLength(50)
                .WithMessage("Last name must not exceed 50 characters.");
    }
}
