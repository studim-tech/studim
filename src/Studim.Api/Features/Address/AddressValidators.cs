using FluentValidation;

namespace Studim.Api.Features.Address;

public class CreateMeAddressValidator : AbstractValidator<AddressCreateRequest>
{
    public CreateMeAddressValidator()
    {
        RuleFor(x => x.Street)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.State)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.ZipCode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Country)
            .NotEmpty()
            .MaximumLength(100);
    }
}

public class UpdateAddressValidator : AbstractValidator<AddressUpdateRequest>
{
    public UpdateAddressValidator()
    {
        RuleFor(x => x.Street)
            .MaximumLength(200)
            .WithMessage("Street must not exceed 200 characters.")
            .When(x => x.Street is not null);

        RuleFor(x => x.City)
            .MaximumLength(100)
            .WithMessage("City must not exceed 100 characters.")
            .When(x => x.City is not null);

        RuleFor(x => x.State)
            .MaximumLength(100)
            .WithMessage("State must not exceed 100 characters.")
            .When(x => x.State is not null);

        RuleFor(x => x.ZipCode)
            .MaximumLength(20)
            .WithMessage("ZipCode must not exceed 20 characters.")
            .When(x => x.ZipCode is not null);

        RuleFor(x => x.Country)
            .MaximumLength(100)
            .WithMessage("Country must not exceed 100 characters.")
            .When(x => x.Country is not null);
    }
}