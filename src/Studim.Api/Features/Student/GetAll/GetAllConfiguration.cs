using Studim.Api.Common.Filtering;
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

public class StudentFilterConfiguration : FilterConfiguration<Domain.Student>
{
    protected override void Configure()
    {
        MapFilter("firstName", s => s.FirstName)
            .AllowOperators(FilterOperator.Equal)
            .AllowStringOperators();
        
        MapFilter("lastName", s => s.LastName)
            .AllowOperators(FilterOperator.Equal)
            .AllowStringOperators();
        
        MapFilter("email", s => s.User!.Email)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In)
            .AllowStringOperators();
    }
}