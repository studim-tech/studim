using FluentValidation;

namespace Studim.Api.Features.University.Create;

public class CreateUniversityValidator : AbstractValidator<CreateUniversityRequest>
{
    public CreateUniversityValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage("Name is required.")
            .MaximumLength(200)
                .WithMessage("Name must not exceed 200 characters.");
    }
}
