using Studim.Api.Features.Auth.GoogleLogin;
using Studim.Api.Features.Auth.Logout;
using Studim.Api.Domain;

namespace Studim.Api.Features.Auth;

public static partial class AuthExtensions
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
        services.AddGoogleAuthentication(configuration);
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
