using FluentValidation;

namespace Studim.Api.Features.Enrollment.Update;

public class UpdateEnrollmentValidator : AbstractValidator<UpdateEnrollmentRequest>
{
    public UpdateEnrollmentValidator()
    {
        RuleFor(x => x.UniversityId)
            .GreaterThan(0)
                .WithMessage("UniversityId must be greater than 0.")
            .When(x => x.UniversityId.HasValue);
    }
}
