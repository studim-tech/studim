namespace Studim.Api.Features.University.Specialization.GetById;

public static class GetByIdSpecializationMapper
{
    public static GetByIdSpecializationResponse ToResponse(
        this Domain.Specialization specialization) => new(
            specialization.Id,
            specialization.UniversityId,
            specialization.University?.Name,
            specialization.Name,
            specialization.CreatedAt,
            specialization.UpdatedAt);
}
