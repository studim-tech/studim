using FluentValidation;

namespace Studim.Api.Features.DocumentType;

public class DocumentTypeCreateValidator : AbstractValidator<DocumentTypeCreateRequest>
{
    public DocumentTypeCreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(200)
            .WithMessage("Name must not exceed 200 characters.");

        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Code is required.")
            .MaximumLength(100)
            .WithMessage("Code must not exceed 100 characters.")
            .Matches("^[A-Za-z0-9_-]+$")
            .WithMessage("Code can only contain letters, numbers, underscores, and hyphens.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description must not exceed 500 characters.")
            .When(x => x.Description is not null);
    }
}

public class DocumentTypeUpdateValidator : AbstractValidator<DocumentTypeUpdateRequest>
{
    public DocumentTypeUpdateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(200)
            .WithMessage("Name must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description must not exceed 500 characters.")
            .When(x => x.Description is not null);
    }
}
