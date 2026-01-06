using FluentValidation;

namespace Studim.Api.Features.University.Specialization.Create;

public class CreateSpecializationValidator : AbstractValidator<CreateUniversitySpecializationRequest>
{
    public CreateSpecializationValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage("Name is required.")
            .MaximumLength(200)
                .WithMessage("Name must not exceed 200 characters.");
    }
}
