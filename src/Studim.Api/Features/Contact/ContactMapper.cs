namespace Studim.Api.Features.Contact;

public static class ContactMapper
{
    public static ContactResponse ToResponse(this Domain.Contact contact)
    {
        return new ContactResponse(
            Id: contact.Id,
            Name: contact.Name,
            PhoneNumber: contact.PhoneNumber,
            Email: contact.Email,
            Description: contact.Description);
    }
    
    public static ContactDetailResponse ToDetailResponse(this Domain.Contact contact)
    {
        return new ContactDetailResponse(
            Id: contact.Id,
            Name: contact.Name,
            StudentId: contact.StudentId,
            PhoneNumber: contact.PhoneNumber,
            Email: contact.Email,
            Description: contact.Description,
            CreatedAt: contact.CreatedAt,
            UpdatedAt: contact.UpdatedAt);
    }

    public static ContactListItem ToListItem(this Domain.Contact contact)
    {
        return new ContactListItem(
            Id: contact.Id,
            Name: contact.Name,
            PhoneNumber: contact.PhoneNumber,
            Email: contact.Email);
    }

    public static Domain.Contact ToDomain(
        this ContactCreateRequest request,
        long studentId)
    {
        return Domain.Contact.Create(
            name: request.Name,
            studentId: studentId,
            phoneNumber: request.PhoneNumber,
            email: request.Email,
            description: request.Description);
    }
}
