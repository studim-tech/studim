using FluentValidation;

namespace Studim.Api.Features.Student.Enrollment.Create;

public class CreateEnrollmentValidator : AbstractValidator<CreateStudentEnrollmentRequest>
{
    public CreateEnrollmentValidator()
    {
        RuleFor(x => x.UniversityId)
            .GreaterThan(0)
                .WithMessage("UniversityId must be greater than 0.");
    }
}
