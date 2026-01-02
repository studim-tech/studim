using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Student.GetAllStudents;

public class StudentSortConfiguration : SortConfiguration<Domain.Student>
{
    protected override void Configure()
    {
        MapSort("id", s => s.Id);
        MapSort("email", s => s.Email);
        MapSort("firstName", s => s.FirstName);
        MapSort("lastName", s => s.LastName);
        MapSort("createdAt", s => s.CreatedAt);
        SetDefaultSort("id");
    }
}

public class StudentFilterConfiguration : FilterConfiguration<Domain.Student>
{
    protected override void Configure()
    {
        MapFilter("email", s => s.Email);
        MapFilter("firstName", s => s.FirstName);
        MapFilter("lastName", s => s.LastName);
    }
}