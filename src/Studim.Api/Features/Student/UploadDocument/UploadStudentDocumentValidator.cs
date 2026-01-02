using FluentValidation;

namespace Studim.Api.Features.Student.UploadDocument;

public class UploadStudentDocumentValidator : AbstractValidator<IFormFileCollection>
{
    public UploadStudentDocumentValidator()
    {
        RuleFor(files => files.Count)
            .GreaterThan(0)
                .WithMessage("At least one file must be uploaded.")
            .LessThanOrEqualTo(5)
                .WithMessage("A maximum of 5 files can be uploaded at once.");

        RuleForEach(files => files).ChildRules(file =>
        {
            file.RuleFor(f => f.Length)
                .GreaterThan(0)
                    .WithMessage("File cannot be empty.")
                .LessThanOrEqualTo(10 * 1024 * 1024)
                    .WithMessage("File size must not exceed 10 MB.");

            file.RuleFor(f => f.ContentType)
                .Must(contentType => contentType is "application/pdf" or "image/jpeg" or "image/png")
                    .WithMessage("Only PDF, JPEG, and PNG files are allowed.");
        });
    }
}
