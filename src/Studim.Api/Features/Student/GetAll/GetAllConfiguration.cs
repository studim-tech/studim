using Studim.Api.Common.Filtering;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Student.GetAll;

public class StudentSortConfiguration : SortConfiguration<Domain.Student>
{
    protected override void Configure()
    {
        MapSort("id", s => s.Id);
        MapSort("firstName", s => s.FirstName);
        MapSort("lastName", s => s.LastName);
        MapSort("email", s => s.User!.Email);
        MapSort("createdAt", s => s.CreatedAt);
        SetDefaultSort("id");
    }
}

public class StudentSearchConfiguration : SearchConfiguration<Domain.Student>
{
    protected override void Configure()
    {
        MapSearchField<string>("firstName", s => s.FirstName);
        MapSearchField<string>("lastName", s => s.LastName);
        MapSearchField<string>("email", s => s.User!.Email);
    }
}

public class StudentFilterConfiguration : FilterConfiguration<Domain.Student>
{
    protected override void Configure()
    {
        MapFilter("firstName", s => s.FirstName)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("lastName", s => s.LastName)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("email", s => s.User!.Email)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
    }
}