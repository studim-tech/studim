using FluentValidation;

namespace Studim.Api.Features.Curator;


public class CuratorCreateValidator : AbstractValidator<CuratorCreateRequest>
{
    public CuratorCreateValidator()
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

public class CuratorUpdateValidator : AbstractValidator<CuratorUpdateRequest>
{
    public CuratorUpdateValidator()
    {
        RuleFor(x => x.FirstName)
            .MaximumLength(100)
            .WithMessage("First name must not exceed 100 characters.");

        RuleFor(x => x.LastName)
            .MaximumLength(100)
            .WithMessage("Last name must not exceed 100 characters.");
    }
}