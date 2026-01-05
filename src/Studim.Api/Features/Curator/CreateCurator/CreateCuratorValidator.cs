using FluentValidation;

namespace Studim.Api.Features.Curator.CreateCurator;

public class CreateCuratorValidator : AbstractValidator<CreateCuratorRequest>
{
    public CreateCuratorValidator()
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
