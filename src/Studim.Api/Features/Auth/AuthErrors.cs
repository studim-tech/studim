using Studim.Api.Common.Result;

namespace Studim.Api.Features.Auth;

public static class AuthErrors
{
    public static Error UserNotFound() =>
        Error.NotFound("User not found");
    
    public static Error MissingClaims() 
        => new("Auth.MissingClaims", "Missing required claims from provider");

    public static Error NoInvitation(string email) 
        => new("Auth.NoInvitation", $"No valid invitation found for email '{email}'");
}