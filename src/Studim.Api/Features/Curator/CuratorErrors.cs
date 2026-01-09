using Studim.Api.Common.Result;

namespace Studim.Api.Features.Curator;

public static class CuratorErrors
{
    public static Error NotFound() 
        => Error.NotFound($"Curator was not found.");
}