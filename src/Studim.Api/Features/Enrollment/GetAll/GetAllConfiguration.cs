using Studim.Api.Common.Filtering;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Enrollment.GetAll;

public class EnrollmentSortConfiguration : SortConfiguration<Domain.Enrollment>
{
    protected override void Configure()
    {
        MapSort("id", e => e.Id);
        MapSort("studentId", e => e.StudentId);
        MapSort("specializationId", e => e.SpecializationId);
        MapSort("status", e => e.Status);
        MapSort("createdAt", e => e.CreatedAt);
        MapSort("updatedAt", e => e.UpdatedAt);
        MapSort("statusChangedAt", e => e.StatusChangedAt);
        SetDefaultSort("id");
    }
}

public class EnrollmentSearchConfiguration : SearchConfiguration<Domain.Enrollment>
{
    protected override void Configure()
    {
        MapSearchField<string>("specializationName", e => e.Specialization!.Name);
        MapSearchField<string>("studentFirstName", e => e.Student!.FirstName);
        MapSearchField<string>("studentLastName", e => e.Student!.LastName);
    }
}

public class EnrollmentFilterConfiguration : FilterConfiguration<Domain.Enrollment>
{
    protected override void Configure()
    {
        MapFilter("studentId", e => e.StudentId)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);
        
        MapFilter("specializationId", e => e.SpecializationId)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);
        
        MapFilter("status", e => e.Status)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);
        
        MapFilter("specializationName", e => e.Specialization!.Name)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("studentFirstName", d => d.Student!.FirstName)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("studentLastName", d => d.Student!.LastName)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();

    }
}
