using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Domain;
using Studim.Api.Features.Auth.Common;
using Studim.Api.Features.Auth.GoogleLogin;
using Studim.Api.Features.Auth.Logout;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Auth;

public static partial class AuthExtensions
{
    public static class CustomClaimTypes
    {
        public const string UserId = "user_id";
        public const string StudentId = "student_id";
        public const string CuratorId = "curator_id";
    }
    
    public static void AddAuthProviders(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddGoogleAuthentication(configuration);
    }
    
    public static void AddAuthPolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy("StudentOnly", policy => 
                policy.RequireRole(UserRole.Student.ToString()))
            .AddPolicy("CuratorOnly", policy => 
                policy.RequireRole(UserRole.Curator.ToString()))
            .AddPolicy("CuratorOrStudent", policy => 
                policy.RequireRole(UserRole.Student.ToString(), UserRole.Curator.ToString()));
    }
    
    public static void AddAuthServices(this IServiceCollection services)
    {
        services.AddScoped<IExternalAuthService, ExternalAuthService>();
        services.AddScoped<IGoogleLoginHandler, GoogleLoginHandler>();
        services.AddScoped<ILogoutHandler, LogoutHandler>();
    }
    
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth")
            .WithTags("Authentication");
        
        group.MapGoogleLoginEndpoint();
        group.MapLogoutEndpoint();
    }
}
