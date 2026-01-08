namespace Studim.Api.Features.University.Specialization.Create;

public static class CreateSpecializationMapper
{
    public static SpecializationResponse ToResponse(
        this Domain.Specialization specialization) => new(
            specialization.Id,
            specialization.UniversityId,
            specialization.Name,
            specialization.CreatedAt,
            specialization.UpdatedAt);

    public static Domain.Specialization ToDomain(
        this SpecializationCreateRequest request,
        long universityId) => Domain.Specialization.Create(
            universityId: universityId,
            name: request.Name);
}
