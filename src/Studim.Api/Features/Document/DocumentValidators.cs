using FluentValidation;

namespace Studim.Api.Features.Document;

public class DocumentUploadValidator : AbstractValidator<DocumentUploadRequest>
{
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
    private const int MaxFilesCount = 10;
    
    public DocumentUploadValidator()
    {
        RuleFor(x => x.TypeId)
            .GreaterThan(0).WithMessage("TypeId must be greater than 0.");

        RuleFor(x => x.Files)
            .NotNull().WithMessage("Files must be provided.")
            .Must(files => files.Count > 0).WithMessage("At least one file must be provided.")
            .Must(files => files.Count <= MaxFilesCount).WithMessage($"Maximum {MaxFilesCount} files allowed.");

        RuleForEach(x => x.Files)
            .Must(file => file.Length > 0).WithMessage("File must not be empty.")
            .Must(file => file.Length <= MaxFileSize).WithMessage("File size must not exceed 10 MB.");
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
