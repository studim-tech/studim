using FluentValidation;

namespace Studim.Api.Features.Student.UpdateStudent;

public class UpdateStudentValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
                .WithMessage("FirstName is required.")
            .MaximumLength(50)
                .WithMessage("FirstName must not exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
                .WithMessage("LastName is required.")
            .MaximumLength(50)
                .WithMessage("LastName must not exceed 50 characters.");
    }
}
