namespace Studim.Api.Features.University.Specialization.GetAll;

public static class GetAllSpecializationsMapper
{
    public static GetUniversitySpecializationResponse ToResponse(this Domain.Specialization specialization)
        => new(
            specialization.Id,
            specialization.UniversityId,
            specialization.Name,
            specialization.CreatedAt,
            specialization.UpdatedAt);
}
