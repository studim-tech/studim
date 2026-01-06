using FluentValidation;

namespace Studim.Api.Features.University.Update;

public class UpdateUniversityValidator : AbstractValidator<UpdateUniversityRequest>
{
    public UpdateUniversityValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(200)
                .WithMessage("Name must not exceed 200 characters.")
            .When(x => x.Name is not null);
    }
}
