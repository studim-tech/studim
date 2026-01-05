using FluentValidation;

namespace Studim.Api.Features.Invitation.State.Update;

public class UpdateStateValidator : AbstractValidator<UpdateInvitationStateRequest>
{
    public UpdateStateValidator()
    {
        RuleFor(x => x.State)
            .IsInEnum()
            .WithMessage("Invalid invitation state.");
    }
}