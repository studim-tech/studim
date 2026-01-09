using Studim.Api.Common.Result;

namespace Studim.Api.Features.Address;

public static class AddressErrors
{
    public static Error NotFound() 
        => Error.NotFound($"Address was not found.");
}