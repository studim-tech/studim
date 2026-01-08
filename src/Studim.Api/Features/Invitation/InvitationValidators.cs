using FluentValidation;

namespace Studim.Api.Features.Invitation;

public class InvitationValidators
{
    
}

public sealed class InvitationCreateValidator : AbstractValidator<InvitationCreateRequest>
{
    public InvitationCreateValidator()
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

public class InvitationStateUpdateValidator : AbstractValidator<InvitationStateUpdateRequest>
{
    public InvitationStateUpdateValidator()
    {
        RuleFor(x => x.State)
            .IsInEnum()
            .WithMessage("Invalid invitation state.");
    }
}