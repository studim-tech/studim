using FluentValidation;
using Studim.Api.Features.Contact.Me.Create;
using Studim.Api.Features.Contact.Me.GetAll;
using Studim.Api.Features.Contact.Me.Update;

namespace Studim.Api.Features.Contact;

public static class ContactExtensions
{
    public static void AddContactServices(this IServiceCollection services)
    {
        services.AddScoped<ICreateMeContactHandler, CreateMeContactHandler>();
        services.AddScoped<IGetAllMeContactsHandler, GetAllMeContactsHandler>();
        services.AddScoped<IUpdateMeContactHandler, UpdateMeContactHandler>();
        
        services.AddScoped<IValidator<ContactCreateRequest>, ContactCreateValidator>();
        services.AddScoped<IValidator<ContactUpdateRequest>, ContactUpdateValidator>();
    }
    
    public static void MapContactEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/contacts");
        
        group.MapCreateMeContactEndpoint();
        group.MapGetAllMeContactsEndpoint();
        group.MapUpdateMeContactEndpoint();
    }
}
