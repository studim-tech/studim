namespace Studim.Api.Features.University.Create;

public static class CreateUniversityMapper
{
    public static CreateUniversityResponse ToResponse(
        this Domain.University university) => new(
            university.Id,
            university.Name,
            university.CreatedAt);

    public static Domain.University ToDomain(
        this CreateUniversityRequest request) => Domain.University.Create(
            name: request.Name);
}
