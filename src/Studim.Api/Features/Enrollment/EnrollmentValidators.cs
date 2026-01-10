using FluentValidation;

namespace Studim.Api.Features.Enrollment;

public class CreateEnrollmentValidator : AbstractValidator<EnrollmentCreateRequest>
{
    public CreateEnrollmentValidator()
    {
        RuleFor(x => x.SpecializationId)
            .GreaterThan(0)
                .WithMessage("SpecializationId must be greater than 0.");
    }
}

public class UpdateEnrollmentValidator : AbstractValidator<EnrollmentUpdateRequest>
{
    public UpdateEnrollmentValidator()
    {
        RuleFor(x => x.SpecializationId)
            .GreaterThan(0)
                .WithMessage("SpecializationId must be greater than 0.")
            .When(x => x.SpecializationId.HasValue);
    }
}

public class UpdateEnrollmentStatusValidator : AbstractValidator<EnrollmentStatusUpdateRequest>
{
    public UpdateEnrollmentStatusValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
                .WithMessage("Status must be a valid enrollment status.");
    }
}
