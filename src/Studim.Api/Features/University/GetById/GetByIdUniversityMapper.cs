namespace Studim.Api.Features.University.GetById;

public static class GetByIdUniversityMapper
{
    public static GetByIdUniversityResponse ToResponse(
        this Domain.University university) => new(
            university.Id,
            university.Name,
            university.CreatedAt,
            university.UpdatedAt);
}
