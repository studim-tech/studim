using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Studim.Api.Features.Auth.Logout;
using System.Security.Claims;
using Studim.Api.Domain;
using Studim.Api.Features.Auth.Login.Google;

namespace Studim.Api.Features.Auth;

public static class AuthExtensions
{
    public static class CustomClaimTypes
    {
        public const string UserId = "user_id";
        public const string StudentId = "student_id";
        public const string CuratorId = "curator_id";
    }
    
    public static class Policies
    {
        public const string StudentOnly = nameof(StudentOnly);
        public const string CuratorOnly = nameof(CuratorOnly);
        public const string CuratorOrStudent = nameof(CuratorOrStudent);
    }
    
    public static void AddAuthProviders(this IServiceCollection services,
        IConfiguration configuration)
    {
        var frontendRedirectUrl = configuration["Authentication:Google:FrontendRedirectUrl"] ?? "/";

        services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        })
        .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
        {
            options.ExpireTimeSpan = TimeSpan.FromDays(7);
            options.SlidingExpiration = true;
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.Name = ".Studim.Auth.Cookie";
            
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
                var userIdClaim = context.Principal?.FindFirst(CustomClaimTypes.UserId);
                if (userIdClaim is not null)
                    return;

                var providerId = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(providerId))
                    return;

                var authService = context.HttpContext.RequestServices.GetRequiredService<IExternalAuthService>();
                var result = await authService.ProcessExternalLoginAsync(
                    context.Principal!,
                    ExternalProvider.Google,
                    context.HttpContext.RequestAborted);

                if (result.IsSuccess)
                {
                    AuthService.EnrichPrincipalWithClaims(context.Principal!, result.Value);
                    context.ShouldRenew = true;
                }
                else
                {
                    context.RejectPrincipal();
                }
            };
        })
        .AddGoogleProvider(configuration, frontendRedirectUrl);
        
        services.AddHttpContextAccessor();
    }
    
    public static void AddAuthPolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.StudentOnly, policy => 
                policy.RequireRole(UserRole.Student.ToString()))
            .AddPolicy(Policies.CuratorOnly, policy => 
                policy.RequireRole(UserRole.Curator.ToString()))
            .AddPolicy(Policies.CuratorOrStudent, policy => 
                policy.RequireRole(UserRole.Student.ToString(), UserRole.Curator.ToString()));
    }
    
    public static void AddAuthServices(this IServiceCollection services)
    {
        services.AddScoped<IExternalAuthService, AuthService>();
        services.AddScoped<IGoogleLoginHandler, GoogleLoginHandler>();
        services.AddScoped<ILogoutHandler, LogoutHandler>();
    }
    
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth")
            .WithTags("Authentication")
            .AllowAnonymous();
        
        group.MapGoogleLoginEndpoint();
        group.MapLogoutEndpoint();
    }
}
