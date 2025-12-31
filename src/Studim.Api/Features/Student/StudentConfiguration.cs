using Studim.Api.Common.Pagination;

namespace Studim.Api.Features.Student;

/// <summary>
/// Sort configuration for Student entity.
/// </summary>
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
