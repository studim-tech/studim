namespace Studim.Api.Features.University.Update;

public static class UpdateUniversityMapper
{
    public static UpdateUniversityResponse ToUpdateResponse(this Domain.University university)
        => new(
            university.Id,
            university.Name,
            university.CreatedAt,
            university.UpdatedAt);
}
