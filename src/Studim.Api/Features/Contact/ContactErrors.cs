using Studim.Api.Common.Result;

namespace Studim.Api.Features.Contact;

public static class ContactErrors
{
    public static Error NotFound(long id) 
        => Error.NotFound($"Contact with ID {id} was not found.");
}
