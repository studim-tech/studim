using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Document.GetAll;

public class DocumentFilterConfiguration : FilterConfiguration<Domain.Document>
{
    protected override void Configure()
    {
        MapFilter("studentId", d => d.StudentId)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);

        MapFilter("typeId", d => d.TypeId)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);

        MapFilter("state", d => d.State)
            .AllowOperators(
                FilterOperator.Equal,
                FilterOperator.NotEqual, 
                FilterOperator.In);

        MapFilter("createdAt", d => d.CreatedAt)
            .AllowComparisons();
    }
}

public class DocumentSortConfiguration : SortConfiguration<Domain.Document>
{
    protected override void Configure()
    {
        MapSort("id", d => d.Id);
        MapSort("state", d => d.State);
        MapSort("createdAt", d => d.CreatedAt);
        MapSort("studentId", d => d.StudentId);
        MapSort("typeId", d => d.TypeId);
        SetDefaultSort("createdAt", SortDirection.Desc);
    }
}
