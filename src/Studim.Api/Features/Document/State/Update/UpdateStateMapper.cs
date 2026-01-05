using Studim.Api.Domain;

namespace Studim.Api.Features.Document.State.Update;

public static class UpdateStateMapper
{
    public static UpdateStateResponse ToResponse(
        this Domain.Document document) => new(
            document.Id,
            document.State,
            document.UpdatedAt);
}
