using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Sorting;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetAllRequirements;

public class DocumentRequirementSortConfiguration : SortConfiguration<DocumentRequirement>
{
    protected override void Configure()
    {
        MapSort("status", r => r.RequiredForStatus);
        MapSort("mandatory", r => r.IsMandatory);
        MapSort("createdAt", r => r.CreatedAt);
        SetDefaultSort("status");
    }
}

public class DocumentRequirementFilterConfiguration : FilterConfiguration<DocumentRequirement>
{
    protected override void Configure()
    {
        MapFilter("mandatory", r => r.IsMandatory)
            .AllowOperators(FilterOperator.Equal);
        
        MapFilter("status", r => r.RequiredForStatus)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);
        
        MapFilter("deadlineAt", r => r.DeadlineAt)
            .AllowComparisons();
        
        MapFilter("documentTypeId", r => r.DocumentTypeId)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);
        
        MapFilter("requiresPhysicalCopy", r => r.IsRequiredPhysicalCopy)
            .AllowOperators(FilterOperator.Equal);
        
        MapFilter("createdAt", r => r.CreatedAt)
            .AllowComparisons();
        
        MapFilter("updatedAt", r => r.UpdatedAt)
            .AllowComparisons();
    }
}
