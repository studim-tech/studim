using Studim.Api.Features.Curator;
using Studim.Api.Features.Student;

namespace Studim.Api.Features.User;

public static class UserMapper
{
    public static UserDetailResponse ToDetailResponse(
        this Domain.User user) => new(
            user.Id,
            user.Email,
            user.Role,
            user.Student?.ToDetailResponse(),
            user.Curator?.ToDetailResponse(),
            user.LastLoginAt,
            user.CreatedAt);
    
    public static UserResponse ToResponse(
        this Domain.User user) => new(
            user.Id,
            user.Email,
            user.Role);
}