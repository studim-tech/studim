using Studim.Api.Common.Result;

namespace Studim.Api.Features.Auth;

public static class AuthErrors
{
    public static Error UserNotAuthorized() 
        => Error.Forbidden("User not found");
    
    public static Error MissingClaims() 
        => Error.Forbidden("User is missing required claims");

    public static Error NoInvitation(string email) 
        => Error.NotFound($"No invitation found for email: {email}");
}