using FluentValidation;

namespace Studim.Api.Features.Document;

public class CreateDocumentValidator : AbstractValidator<CreateDocumentDetailedRequest>
{
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
    private const int MaxFilesCount = 10;
    
    public CreateDocumentValidator()
    {
        RuleFor(x => x.StudentId)
            .GreaterThan(0)
            .WithMessage("Student ID must be greater than 0.");
        
        RuleFor(x => x.TypeId)
            .GreaterThan(0)
            .WithMessage("Document type ID must be greater than 0.");
        
        RuleFor(x => x.State)
            .IsInEnum()
            .WithMessage("Invalid document state.");
        
        RuleFor(x => x.Files)
            .NotNull().WithMessage("Files must be provided.")
            .Must(files => files.Count > 0).WithMessage("At least one file must be provided.")
            .Must(files => files.Count <= MaxFilesCount).WithMessage($"Maximum {MaxFilesCount} files allowed.");

        RuleForEach(x => x.Files)
            .Must(file => file.Length > 0).WithMessage("File must not be empty.")
            .Must(file => file.Length <= MaxFileSize).WithMessage("File size must not exceed 10 MB.");
    }
}

public class SubmitOrUpdateDocumentValidator : AbstractValidator<CreateDocumentRequest>
{
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
    private const int MaxFilesCount = 10;
    
    public SubmitOrUpdateDocumentValidator()
    {
        RuleFor(x => x.TypeId)
            .GreaterThan(0)
            .WithMessage("Document type ID must be greater than 0.");
        
        RuleFor(x => x.Files)
            .NotNull().WithMessage("Files must be provided.")
            .Must(files => files.Count > 0).WithMessage("At least one file must be provided.")
            .Must(files => files.Count <= MaxFilesCount).WithMessage($"Maximum {MaxFilesCount} files allowed.");

        RuleForEach(x => x.Files)
            .Must(file => file.Length > 0).WithMessage("File must not be empty.")
            .Must(file => file.Length <= MaxFileSize).WithMessage("File size must not exceed 10 MB.");
    }
}

public class DocumentUploadValidator : AbstractValidator<DocumentFileUploadRequest>
{
    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
    private const int MaxFilesCount = 10;
    
    public DocumentUploadValidator()
    {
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
