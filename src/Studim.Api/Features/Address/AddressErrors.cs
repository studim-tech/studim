using Studim.Api.Common.Result;

namespace Studim.Api.Features.Address;

public static class AddressErrors
{
    public static Error NotFound(long id) 
        => Error.NotFound($"Address with ID {id} was not found.");
}