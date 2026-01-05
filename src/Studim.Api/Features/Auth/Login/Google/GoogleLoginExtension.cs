using Microsoft.AspNetCore.Authentication;

namespace Studim.Api.Features.Auth.Login.Google;

public static class GoogleLoginExtension
{
    public static AuthenticationBuilder AddGoogleProvider(
        this AuthenticationBuilder builder,
        IConfiguration configuration,
        string frontendRedirectUrl)
    {
        var clientId = configuration["Authentication:Google:ClientId"]!;
        var clientSecret = configuration["Authentication:Google:ClientSecret"]!;
        var callbackPath = configuration["Authentication:Google:CallbackPath"]!;

        return builder.AddGoogle(options =>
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
                    Domain.ExternalProvider.Google,
                    ctx.HttpContext.RequestAborted);

                if (result.IsFailure)
                {
                    ctx.Fail(result.Error.Description);
                    return;
                }

                AuthService.EnrichPrincipalWithClaims(ctx.Principal!, result.Value);
            };

            options.Events.OnRedirectToAuthorizationEndpoint = context =>
            {
                if (!string.IsNullOrEmpty(frontendRedirectUrl))
                    context.Properties.Items["frontendRedirectUrl"] = frontendRedirectUrl;

                context.Response.Redirect(context.RedirectUri);
                return Task.CompletedTask;
            };
        });
    }
}