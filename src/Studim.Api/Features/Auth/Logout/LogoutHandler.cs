using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Auth.Logout;

public record LogoutResponse(
    bool Success, 
    string Message);

public interface ILogoutHandler
{
    /// <summary>
    /// Handles user logout by clearing the authentication cookie
    /// </summary>
    /// <param name="httpContext">The HTTP context</param>
    Task<Result<LogoutResponse>> HandleAsync(HttpContext httpContext);
}

public class LogoutHandler(ILogger<LogoutHandler> logger) : ILogoutHandler
{
    public async Task<Result<LogoutResponse>> HandleAsync(HttpContext httpContext)
    {
        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return new LogoutResponse(true, "Successfully logged out");
    }
}
