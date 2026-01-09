using FluentValidation;

namespace Studim.Api.Features.Document;

public class DocumentValidators
{
    
}

public class DocumentUploadValidator : AbstractValidator<DocumentUploadRequest>
{
    private static readonly string[] AllowedContentTypes =
    [
        "application/pdf",
        "image/jpeg",
        "image/png",
        "image/gif",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    ];
    
    public DocumentUploadValidator()
    {
        RuleFor(x => x.TypeId)
            .GreaterThan(0).WithMessage("TypeId must be greater than 0.");

        RuleFor(x => x.File)
            .NotNull().WithMessage("File must be provided.")
            .Must(file => file.Length > 0).WithMessage("File must not be empty.")
            .Must(file => file.Length <= 10 * 1024 * 1024).WithMessage("File size must not exceed 10 MB.");
    }
}

public class DocumentUpdateStateValidator : AbstractValidator<DocumentStateUpdateRequest>
{
    public DocumentUpdateStateValidator()
    {
        RuleFor(x => x.State)
            .IsInEnum()
            .WithMessage("Invalid document state.");
    }
}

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
