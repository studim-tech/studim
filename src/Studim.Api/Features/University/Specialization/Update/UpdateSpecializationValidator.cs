using FluentValidation;

namespace Studim.Api.Features.University.Specialization.Update;

public class UpdateSpecializationValidator : AbstractValidator<UpdateSpecializationRequest>
{
    public UpdateSpecializationValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(200)
                .WithMessage("Name must not exceed 200 characters.")
            .When(x => x.Name is not null);
    }
}
