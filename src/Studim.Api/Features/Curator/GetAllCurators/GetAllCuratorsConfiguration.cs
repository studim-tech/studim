using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Curator.GetAllCurators;

public class CuratorSortConfiguration : SortConfiguration<Domain.Curator>
{
    protected override void Configure()
    {
        MapSort("id", c => c.Id);
        MapSort("firstName", c => c.FirstName);
        MapSort("lastName", c => c.LastName);
        MapSort("createdAt", c => c.CreatedAt);
        SetDefaultSort("id");
    }
}

public class CuratorFilterConfiguration : FilterConfiguration<Domain.Curator>
{
    protected override void Configure()
    {
        MapFilter("firstName", c => c.FirstName);
        MapFilter("lastName", c => c.LastName);
    }
}
