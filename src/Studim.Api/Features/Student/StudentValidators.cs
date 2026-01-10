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
        
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("PhoneNumber is required.")
            .MaximumLength(20)
            .WithMessage("PhoneNumber must not exceed 20 characters.");
        
        RuleFor(x => x.DateOfBirth)
            .LessThan(DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("DateOfBirth must be in the past.");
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
            .WithMessage("FirstName must not exceed 50 characters.")
            .When(x => x.FirstName is not null);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("LastName is required.")
            .MaximumLength(50)
            .WithMessage("LastName must not exceed 50 characters.")
            .When(x => x.LastName is not null);
        
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("PhoneNumber is required.")
            .MaximumLength(20)
            .WithMessage("PhoneNumber must not exceed 20 characters.")
            .When(x => x.PhoneNumber is not null);
        
        RuleFor(x => x.DateOfBirth)
            .LessThan(DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("DateOfBirth must be in the past.")
            .When(x => x.DateOfBirth is not null);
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
