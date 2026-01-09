using Studim.Api.Common.Result;

namespace Studim.Api.Features.Curator;

public static class CuratorErrors
{
    public static Error NotFound() 
        => Error.NotFound($"Curator was not found.");
    
    public static Error AlreadyExists(long id) 
        => Error.Conflict($"Curator profile for user ID '{id}' already exists.");
}