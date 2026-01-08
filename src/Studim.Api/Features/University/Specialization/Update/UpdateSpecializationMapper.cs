namespace Studim.Api.Features.University.Specialization.Update;

public static class UpdateSpecializationMapper
{
    public static SpecializationResponse ToResponse(this Domain.Specialization specialization)
        => new(
            specialization.Id,
            specialization.UniversityId,
            specialization.Name,
            specialization.CreatedAt,
            specialization.UpdatedAt);
}
