using FluentValidation;
using Studim.Api.Domain;

namespace Studim.Api.Features.Enrollment.Status.Update;

public class UpdateEnrollmentStatusValidator : AbstractValidator<UpdateEnrollmentStatusRequest>
{
    public UpdateEnrollmentStatusValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
                .WithMessage("Status must be a valid enrollment status.");
    }
}
