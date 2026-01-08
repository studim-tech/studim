using FluentValidation;

namespace Studim.Api.Features.University;

public class UniversityValidators
{
    
}

public class UniversityUpdateValidator : AbstractValidator<UniversityUpdateRequest>
{
    public UniversityUpdateValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(200)
            .WithMessage("Name must not exceed 200 characters.")
            .When(x => x.Name is not null);
    }
}


public class UniversityCreateValidator : AbstractValidator<UniversityCreateRequest>
{
    public UniversityCreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(200)
            .WithMessage("Name must not exceed 200 characters.");
    }
}

public class CreateSpecializationValidator : AbstractValidator<SpecializationCreateRequest>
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

public class UpdateSpecializationValidator : AbstractValidator<SpecializationUpdateRequest>
{
    public UpdateSpecializationValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(200)
            .WithMessage("Name must not exceed 200 characters.")
            .When(x => x.Name is not null);
    }
}
