using FluentValidation;

namespace Studim.Api.Features.Specialization.Update;

public class UpdateValidator : AbstractValidator<UpdateSpecializationRequest>
{
    public UpdateValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(200)
                .WithMessage("Name must not exceed 200 characters.")
            .When(x => x.Name is not null);
    }
}
