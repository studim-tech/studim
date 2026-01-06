using FluentValidation;

namespace Studim.Api.Features.Curator.Me.Update;

public class UpdateMeValidator : AbstractValidator<UpdateMeRequest>
{
    public UpdateMeValidator()
    {
        RuleFor(x => x.FirstName)
            .MaximumLength(100)
                .WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.LastName)
            .MaximumLength(100)
                .WithMessage("Last name must not exceed 100 characters.");
    }
}