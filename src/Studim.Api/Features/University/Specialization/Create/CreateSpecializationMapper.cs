namespace Studim.Api.Features.University.Specialization.Create;

public static class CreateSpecializationMapper
{
    public static CreateUniversitySpecializationResponse ToResponse(
        this Domain.Specialization specialization) => new(
            specialization.Id,
            specialization.UniversityId,
            specialization.Name,
            specialization.CreatedAt);

    public static Domain.Specialization ToDomain(
        this CreateUniversitySpecializationRequest request,
        long universityId) => Domain.Specialization.Create(
            universityId: universityId,
            name: request.Name);
}
