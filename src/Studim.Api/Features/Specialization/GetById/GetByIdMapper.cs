namespace Studim.Api.Features.Specialization.GetById;

public static class GetByIdMapper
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
