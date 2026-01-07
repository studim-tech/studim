namespace Studim.Api.Features.University;

public static class UniversityMapper
{
    public static UniversityResponse ToResponse(this Domain.University university) => new(
        university.Id,
        university.Name,
        university.CreatedAt,
        university.UpdatedAt);

    public static UniversityListItem ToListItem(this Domain.University university) => new(
        university.Id,
        university.Name,
        university.CreatedAt,
        university.UpdatedAt);

    public static Domain.University ToDomain(this UniversityCreateRequest request) =>
        Domain.University.Create(request.Name);
}
