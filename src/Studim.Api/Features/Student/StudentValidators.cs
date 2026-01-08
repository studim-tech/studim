using FluentValidation;

namespace Studim.Api.Features.Student;

public class StudentValidators
{
    
}

public class StudentCreateValidator : AbstractValidator<StudentCreateRequest>
{
    public StudentCreateValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("FirstName is required.")
            .MaximumLength(50)
            .WithMessage("FirstName must not exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("LastName is required.")
            .MaximumLength(50)
            .WithMessage("LastName must not exceed 50 characters.");
    }
}

public class StudentUpdateValidator : AbstractValidator<StudentUpdateRequest>
{
    public StudentUpdateValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("FirstName is required.")
            .MaximumLength(50)
            .WithMessage("FirstName must not exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("LastName is required.")
            .MaximumLength(50)
            .WithMessage("LastName must not exceed 50 characters.");
    }
}


public class StudentStatusUpdateValidator : AbstractValidator<StudentStatusUpdateRequest>
{
    public StudentStatusUpdateValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid status value");

        RuleFor(x => x.Comment)
            .MaximumLength(500)
            .WithMessage("Comment must not exceed 500 characters");
    }
}
