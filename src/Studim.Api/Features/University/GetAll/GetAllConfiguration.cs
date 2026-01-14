using Studim.Api.Common.Filtering;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.University.GetAll;

public class UniversitySortConfiguration : SortConfiguration<Domain.University>
{
    protected override void Configure()
    {
        MapSort("id", u => u.Id);
        MapSort("name", u => u.Name);
        MapSort("createdAt", u => u.CreatedAt);
        MapSort("updatedAt", u => u.UpdatedAt);
        SetDefaultSort("id");
    }
}

public class UniversitySearchConfiguration : SearchConfiguration<Domain.University>
{
    protected override void Configure()
    {
        MapSearchField<string>("name", u => u.Name);
    }
}

public class UniversityFilterConfiguration : FilterConfiguration<Domain.University>
{
    protected override void Configure()
    {
        MapFilter("name", u => u.Name)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
    }
}
