using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Invitation.GetAll;

public class InvitationSearchConfiguration : SearchConfiguration<Domain.Invitation>
{
    protected override void Configure()
    {
        MapSearchField<string>("email", i => i.Email);
    }
}

public class InvitationFilterConfiguration : FilterConfiguration<Domain.Invitation>
{
    protected override void Configure()
    {
        MapFilter("email", i => i.Email)
            .AllowOperators(FilterOperator.Contains, FilterOperator.Equal);

        MapFilter("state", i => i.State)
            .AllowOperators(
                FilterOperator.Equal,
                FilterOperator.NotEqual,
                FilterOperator.In);

        MapFilter("expiresAt", i => i.ExpiresAt)
            .AllowComparisons();

        MapFilter("createdAt", i => i.CreatedAt)
            .AllowComparisons();
    }
}

public class InvitationSortConfiguration : SortConfiguration<Domain.Invitation>
{
    protected override void Configure()
    {
        MapSort("email", i => i.Email);
        MapSort("state", i => i.State);
        MapSort("expiresAt", i => i.ExpiresAt);
        MapSort("createdAt", i => i.CreatedAt);
        SetDefaultSort("createdAt", SortDirection.Desc);
    }
}
