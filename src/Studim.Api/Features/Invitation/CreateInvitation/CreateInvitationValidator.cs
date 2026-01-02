using FluentValidation;

namespace Studim.Api.Features.Invitation.CreateInvitation;

public sealed class CreateInvitationValidator : AbstractValidator<CreateInvitationRequest>
{
    public CreateInvitationValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
                .WithMessage("Email is required")
            .EmailAddress()
                .WithMessage("Invalid email format")
            .MaximumLength(255)
                .WithMessage("Email must not exceed 255 characters");
    }
}