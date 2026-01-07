using FluentValidation;

namespace Studim.Api.Features.University.Create;

public class CreateValidator : AbstractValidator<UniversityCreateRequest>
{
    public CreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage("Name is required.")
            .MaximumLength(200)
                .WithMessage("Name must not exceed 200 characters.");
    }
}
