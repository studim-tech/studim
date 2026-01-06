using FluentValidation;

namespace Studim.Api.Features.Document.Me.Upload;

public class UploadValidator : AbstractValidator<UploadRequest>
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
    
    public UploadValidator()
    {
        RuleFor(x => x.TypeId)
            .GreaterThan(0).WithMessage("TypeId must be greater than 0.");

        RuleFor(x => x.File)
            .NotNull().WithMessage("File must be provided.")
            .Must(file => file.Length > 0).WithMessage("File must not be empty.")
            .Must(file => file.Length <= 10 * 1024 * 1024).WithMessage("File size must not exceed 10 MB.");
    }
}