namespace Studim.Api.Features.Specialization.Update;

public static class UpdateMapper
{
    public static UpdateSpecializationResponse ToUpdateResponse(this Domain.Specialization specialization)
        => new(
            specialization.Id,
            specialization.UniversityId,
            specialization.Name,
            specialization.CreatedAt,
            specialization.UpdatedAt);
}
