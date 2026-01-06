using FluentValidation;

namespace Studim.Api.Features.Curator.Me.Create;

public class CreateMeValidator : AbstractValidator<CreateMeRequest>
{
    public CreateMeValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
                .WithMessage("FirstName is required.")
            .MaximumLength(100)
                .WithMessage("FirstName must not exceed 100 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
                .WithMessage("LastName is required.")
            .MaximumLength(100)
                .WithMessage("LastName must not exceed 100 characters.");
    }
}
