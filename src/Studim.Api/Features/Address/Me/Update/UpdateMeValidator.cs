using FluentValidation;

namespace Studim.Api.Features.Address.Me.Update;

public class UpdateMeAddressValidator : AbstractValidator<UpdateMeAddressRequest>
{
    public UpdateMeAddressValidator()
    {
        RuleFor(x => x.Street)
            .MaximumLength(200);

        RuleFor(x => x.City)
            .MaximumLength(100);

        RuleFor(x => x.State)
            .MaximumLength(100);

        RuleFor(x => x.ZipCode)
            .MaximumLength(20);

        RuleFor(x => x.Country)
            .MaximumLength(100);
    }
}
