using FluentValidation;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document.UpdateRequirement;

public class UpdateDocumentRequirementValidator : AbstractValidator<UpdateDocumentRequirementRequest>
{
    public UpdateDocumentRequirementValidator()
    {
        RuleFor(x => x.DocumentTypeId)
            .GreaterThan(0)
                .WithMessage("DocumentTypeId must be a positive number.");

        RuleFor(x => x.RequiredForStatus)
            .IsInEnum()
                .WithMessage("RequiredForStatus must be a valid StudentStatus value.");

        RuleFor(x => x.DeadlineAt)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("DeadlineAt must be today or in the future.")
            .When(x => x.DeadlineAt.HasValue);
    }
}
