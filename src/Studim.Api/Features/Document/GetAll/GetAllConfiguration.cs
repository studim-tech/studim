﻿using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Document.GetAll;

public class DocumentSearchConfiguration : SearchConfiguration<Domain.Document>
{
    protected override void Configure()
    {
        MapSearchField<string>("typeName", d => d.Type!.Name);
        MapSearchField<string>("typeCode", d => d.Type!.Code);
        MapSearchField<string>("studentFirstName", d => d.Student!.FirstName);
        MapSearchField<string>("studentLastName", d => d.Student!.LastName);
    }
}

public class DocumentFilterConfiguration : FilterConfiguration<Domain.Document>
{
    protected override void Configure()
    {
        MapFilter("studentId", d => d.StudentId)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);

        MapFilter("typeId", d => d.TypeId)
            .AllowOperators(FilterOperator.Equal, FilterOperator.In);
        
        MapFilter("typeName", d => d.Type!.Name)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("typeCode", d => d.Type!.Code)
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
