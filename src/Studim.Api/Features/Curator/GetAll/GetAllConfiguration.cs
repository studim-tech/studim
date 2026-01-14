using Studim.Api.Common.Filtering;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Curator.GetAll;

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

public class CuratorSearchConfiguration : SearchConfiguration<Domain.Curator>
{
    protected override void Configure()
    {
        MapSearchField<string>("firstName", c => c.FirstName);
        MapSearchField<string>("lastName", c => c.LastName);
    }
}

public class CuratorFilterConfiguration : FilterConfiguration<Domain.Curator>
{
    protected override void Configure()
    {
        MapFilter("firstName", c => c.FirstName)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("lastName", c => c.LastName)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
    }
}
