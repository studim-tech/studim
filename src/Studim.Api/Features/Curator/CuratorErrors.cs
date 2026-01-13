using Studim.Api.Common.Result;

namespace Studim.Api.Features.Curator;

public static class CuratorErrors
{
    public static Error NotFound(long? curatorId) 
        => Error.NotFound($"Curator with ID {curatorId} was not found.");
}