using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Studim.Api.Domain;
using Studim.Api.Features.Auth.Common;

namespace Studim.Api.Features.Auth;

public partial class AuthExtensions
{
    private static void AddGoogleAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        var clientId = configuration["Authentication:Google:ClientId"]!;
        var clientSecret = configuration["Authentication:Google:ClientSecret"]!;
        var callbackPath = configuration["Authentication:Google:CallbackPath"]!;
        var frontendRedirectUrl = configuration["Authentication:Google:FrontendRedirectUrl"] ?? "/";
        
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
        })
        .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
        {
            options.ExpireTimeSpan = TimeSpan.FromDays(7);
            options.SlidingExpiration = true;
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.Name = "Studim.Auth";
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
            
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
            
            options.Events.OnValidatePrincipal = async context =>
            {
                var userIdClaim = context.Principal?.FindFirst(AuthExtensions.CustomClaimTypes.UserId);
                if (userIdClaim is null)
                {
                    var providerId = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                    if (!string.IsNullOrEmpty(providerId))
                    {
                        var authService = context.HttpContext.RequestServices.GetRequiredService<IExternalAuthService>();
                        var result = await authService.ProcessExternalLoginAsync(
                            context.Principal!,
                            ExternalProvider.Google,
                            context.HttpContext.RequestAborted);
                        
                        if (result.IsSuccess)
                        {
                            ExternalAuthService.EnrichPrincipalWithClaims(context.Principal!, result.Value);
                            context.ShouldRenew = true;
                        }
                        else
                        {
                            context.RejectPrincipal();
                        }
                    }
                }
            };
        })
        .AddGoogle(options =>
        {
            options.ClientId = clientId;
            options.ClientSecret = clientSecret;
            options.CallbackPath = callbackPath;
            options.SaveTokens = true;
            
            options.Scope.Add("profile");
            options.Scope.Add("email");
            
            options.Events.OnTicketReceived = async ctx =>
            {
                var authService = ctx.HttpContext.RequestServices.GetRequiredService<IExternalAuthService>();
                var result = await authService.ProcessExternalLoginAsync(
                    ctx.Principal!,
                    ExternalProvider.Google,
                    ctx.HttpContext.RequestAborted);

                if (result.IsFailure)
                {
                    ctx.Fail(result.Error.Description);
                    return;
                }

                ExternalAuthService.EnrichPrincipalWithClaims(ctx.Principal!, result.Value);
            };
            
            options.Events.OnRedirectToAuthorizationEndpoint = context =>
            {
                if (!string.IsNullOrEmpty(frontendRedirectUrl))
                    context.Properties.Items["frontend_redirect"] = frontendRedirectUrl;

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };
        });
        
        services.AddHttpContextAccessor();
    }
}