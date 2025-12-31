using Microsoft.AspNetCore.Mvc;

namespace Studim.Api.Common.Pagination;

public record PaginationRequest(
    [FromQuery] int Page = 1,
    [FromQuery] int Limit = 10,
    [FromQuery] string? OrderBy = null)
{
    public const int MaxLimit = 100;
    public const int DefaultLimit = 10;
    public int GetPage() => Math.Max(1, Page);
    public int GetLimit() => Math.Clamp(Limit, 1, MaxLimit);
    public int GetSkip() => (GetPage() - 1) * GetLimit();
}
