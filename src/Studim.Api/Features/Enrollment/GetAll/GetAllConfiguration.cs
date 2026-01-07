using Studim.Api.Common.Filtering;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Enrollment.GetAll;

public class EnrollmentSortConfiguration : SortConfiguration<Domain.Enrollment>
{
    protected override void Configure()
    {
        MapSort("id", e => e.Id);
        MapSort("studentId", e => e.StudentId);
        MapSort("universityId", e => e.UniversityId);
        MapSort("status", e => e.Status);
        MapSort("createdAt", e => e.CreatedAt);
        MapSort("updatedAt", e => e.UpdatedAt);
        MapSort("statusChangedAt", e => e.StatusChangedAt);
        SetDefaultSort("id");
    }
}

public class EnrollmentFilterConfiguration : FilterConfiguration<Domain.Enrollment>
{
    protected override void Configure()
    {
        MapFilter("studentId", e => e.StudentId);
        MapFilter("universityId", e => e.UniversityId);
        MapFilter("universityName", e => e.University!.Name);
        
        MapFilter("studentFirstName", d => d.Student!.FirstName)
            .AllowOperators(FilterOperator.Equal)
            .AllowStringOperators();
        
        MapFilter("studentLastName", d => d.Student!.LastName)
            .AllowOperators(FilterOperator.Equal)
            .AllowStringOperators();
        
        MapFilter("status", e => e.Status);
    }
}
