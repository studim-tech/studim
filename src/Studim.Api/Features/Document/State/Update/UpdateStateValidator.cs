using FluentValidation;

namespace Studim.Api.Features.Document.State.Update;

public class UpdateStateValidator : AbstractValidator<UpdateStateRequest>
{
    public UpdateStateValidator()
    {
        RuleFor(x => x.State)
            .IsInEnum()
                .WithMessage("Invalid document state.");
    }
}