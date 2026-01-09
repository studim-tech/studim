namespace Studim.Api.Common.Extensions;

public static class SwaggerExtensions
{
    public static void AddSwagger(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSwaggerGen();
        services.AddOpenApi();
    }

    public static void UseSwaggerInDevelopment(this WebApplication app)
    {
        var useDevMode = app.Environment.EnvironmentName is "Development" or "Docker";
        
        if (!useDevMode) 
            return;

        app.MapOpenApi();
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Studim API V1");
            options.RoutePrefix = string.Empty;
            
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
        });
    }
}
