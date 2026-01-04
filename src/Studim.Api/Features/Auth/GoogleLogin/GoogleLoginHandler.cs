using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Auth.GoogleLogin;

public interface IGoogleLoginHandler
{
    /// <summary>
    /// Initiates the Google OAuth login flow
    /// </summary>
    /// <param name="httpContext">The HTTP context</param>
    /// <param name="returnUrl">Optional URL to redirect to after successful login</param>
    IResult HandleLoginAsync(HttpContext httpContext, string? returnUrl);
    
    /// <summary>
    /// Handles the callback from Google after user authorization
    /// </summary>
    /// <param name="httpContext">The HTTP context</param>
    Task<IResult> HandleCallbackAsync(HttpContext httpContext);
}

public class GoogleLoginHandler(IConfiguration configuration) : IGoogleLoginHandler
{
    public IResult HandleLoginAsync(HttpContext httpContext, string? returnUrl)
    {
        var frontendRedirectUrl = configuration["Authentication:Google:FrontendRedirectUrl"] ?? "/";
        var redirectUri = !string.IsNullOrWhiteSpace(returnUrl) 
            ? returnUrl 
            : frontendRedirectUrl;
        
        var properties = new AuthenticationProperties
        {
            RedirectUri = "/auth/google/callback",
            Items =
            {
                ["returnUrl"] = redirectUri
            }
        };
        return Results.Challenge(properties, [GoogleDefaults.AuthenticationScheme]);
    }

    public async Task<IResult> HandleCallbackAsync(HttpContext httpContext)
    {
        var authenticateResult = await httpContext.AuthenticateAsync();
        if (!authenticateResult.Succeeded)
        {
            var errorRedirectUrl = configuration["Authentication:Google:ErrorRedirectUrl"] 
                                   ?? "/login?error=auth_failed";
            return Results.Redirect(errorRedirectUrl);
        }
        
        var returnUrl = authenticateResult.Properties?.Items["returnUrl"] 
            ?? configuration["Authentication:Google:FrontendRedirectUrl"] 
            ?? "/";
        
        return Results.Redirect(returnUrl);
    }
}
