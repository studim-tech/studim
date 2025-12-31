using FluentValidation;
using Studim.Api.Domain;

namespace Studim.Api.Features.Student.StatusUpdate;

public class UpdateStudentStatusValidator : AbstractValidator<UpdateStatusRequest>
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
