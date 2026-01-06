namespace Studim.Api.Features.User.Me.Get;

public static class GetMeMapper
{
    public static GetMeUserResponse ToResponse(
        this Domain.User user) => new(
            user.Id,
            user.Email,
            user.Role,
            user.Student is not null
                ? new StudentInfo(
                    user.Student.Id,
                    user.Student.FirstName,
                    user.Student.LastName,
                    user.Student.Status)
                : null,
            user.Curator is not null
                ? new CuratorInfo(
                    user.Curator.Id,
                    user.Curator.FirstName,
                    user.Curator.LastName)
                : null,
            user.LastLoginAt,
            user.CreatedAt);
}