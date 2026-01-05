using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;

namespace Studim.Api.Features.Auth.Login.Google;

public interface IGoogleLoginHandler
{
    /// <summary>
    /// Initiates the Google OAuth login flow
    /// </summary>
    /// <param name="httpContext">The HTTP context</param>
    IResult HandleLogin(HttpContext httpContext);
    
    /// <summary>
    /// Handles the callback from Google after user authorization
    /// </summary>
    /// <param name="httpContext">The HTTP context</param>
    Task<IResult> HandleCallbackAsync(HttpContext httpContext);
}

public class GoogleLoginHandler(IConfiguration configuration) : IGoogleLoginHandler
{
    public IResult HandleLogin(HttpContext httpContext)
    {
        var frontendRedirectUrl = configuration["Authentication:Google:FrontendRedirectUrl"]!;
        var properties = new AuthenticationProperties
        {
            RedirectUri = "/auth/google/callback",
            Items =
            {
                ["frontendRedirectUrl"] = frontendRedirectUrl
            }
        };
        return Results.Challenge(properties, [GoogleDefaults.AuthenticationScheme]);
    }

    public async Task<IResult> HandleCallbackAsync(HttpContext httpContext)
    {
        var authenticateResult = await httpContext.AuthenticateAsync();
        if (!authenticateResult.Succeeded)
        {
            var errorRedirectUrl = configuration["Authentication:Google:ErrorRedirectUrl"]!;
            return Results.Redirect(errorRedirectUrl);
        }
        
        var returnUrl = authenticateResult.Properties?.Items["frontendRedirectUrl"] 
            ?? configuration["Authentication:Google:FrontendRedirectUrl"]!;
        
        return Results.Redirect(returnUrl);
    }
}
