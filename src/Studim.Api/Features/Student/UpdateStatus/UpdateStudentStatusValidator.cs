using FluentValidation;

namespace Studim.Api.Features.Student.UpdateStatus;

public class UpdateStudentStatusValidator : AbstractValidator<UpdateStudentStatusRequest>
{
    public UpdateStudentStatusValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid status value");

        RuleFor(x => x.Comment)
            .MaximumLength(500)
            .WithMessage("Comment must not exceed 500 characters");
    }
}
