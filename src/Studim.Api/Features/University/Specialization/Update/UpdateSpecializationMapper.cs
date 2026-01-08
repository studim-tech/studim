namespace Studim.Api.Features.University.Specialization.Update;


public static class UpdateSpecializationMapper
{
    public static UpdateSpecializationResponse ToUpdateResponse(this Domain.Specialization specialization)
        => new(
            specialization.Id,
            specialization.UniversityId,
            specialization.Name,
            specialization.CreatedAt,
            specialization.UpdatedAt);
}
