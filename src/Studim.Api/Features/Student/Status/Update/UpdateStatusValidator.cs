using FluentValidation;

namespace Studim.Api.Features.Student.Status.Update;

public class UpdateStatusValidator : AbstractValidator<UpdateRequest>
{
    public UpdateStatusValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid status value");

        RuleFor(x => x.Comment)
            .MaximumLength(500)
            .WithMessage("Comment must not exceed 500 characters");
    }
}
