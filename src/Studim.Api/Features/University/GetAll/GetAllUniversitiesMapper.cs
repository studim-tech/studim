namespace Studim.Api.Features.University.GetAll;

public static class GetAllUniversitiesMapper
{
    public static UniversityDto ToResponse(
        this Domain.University university) => new(
            university.Id,
            university.Name,
            university.CreatedAt,
            university.UpdatedAt);
}
