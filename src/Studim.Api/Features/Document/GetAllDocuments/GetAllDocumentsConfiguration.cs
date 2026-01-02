using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Sorting;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetAllDocuments;

public class StudentDocumentFilterConfiguration : FilterConfiguration<StudentDocument>
{
    protected override void Configure()
    {
        MapFilter("studentId", d => d.StudentId)
            .AllowOperators(FilterOperator.In);

        MapFilter("requirementId", d => d.DocumentRequirementId)
            .AllowOperators(FilterOperator.In);

        MapFilter("state", d => d.State)
            .AllowOperators(
                FilterOperator.NotEqual, 
                FilterOperator.In);

        MapFilter("createdAt", d => d.CreatedAt)
            .AllowComparisons();
    }
}

public class StudentDocumentSortConfiguration : SortConfiguration<StudentDocument>
{
    protected override void Configure()
    {
        MapSort("state", d => d.State);
        MapSort("createdAt", d => d.CreatedAt);
        MapSort("studentId", d => d.StudentId);
        SetDefaultSort("createdAt", SortDirection.Desc);
    }
}
