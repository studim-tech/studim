using Studim.Api.Common.Filtering;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.DocumentType.GetAll;

public class TypeSortConfiguration : SortConfiguration<Domain.DocumentType>
{
    protected override void Configure()
    {
        MapSort("name", t => t.Name);
        MapSort("code", t => t.Code);
        MapSort("createdAt", t => t.CreatedAt);
        SetDefaultSort("name");
    }
}

public class TypeSearchConfiguration : SearchConfiguration<Domain.DocumentType>
{
    protected override void Configure()
    {
        MapSearchField<string>("name", t => t.Name);
        MapSearchField<string>("code", t => t.Code);
    }
}

public class TypeFilterConfiguration : FilterConfiguration<Domain.DocumentType>
{
    protected override void Configure()
    {
        MapFilter("name", t => t.Name)
            .AllowOperators(
                FilterOperator.Equal, 
                FilterOperator.Contains, 
                FilterOperator.StartsWith, 
                FilterOperator.EndsWith);
        
        MapFilter("code", t => t.Code)
            .AllowOperators(
                FilterOperator.Equal, 
                FilterOperator.Contains, 
                FilterOperator.StartsWith, 
                FilterOperator.EndsWith);
        
        MapFilter("createdAt", t => t.CreatedAt)
            .AllowComparisons();
        
        MapFilter("updatedAt", t => t.UpdatedAt)
            .AllowComparisons();
    }
}
