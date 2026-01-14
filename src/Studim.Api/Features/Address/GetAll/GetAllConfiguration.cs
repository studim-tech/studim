using Studim.Api.Common.Filtering;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Features.Address.GetAll;

public class AddressSortConfiguration : SortConfiguration<Domain.Address>
{
    protected override void Configure()
    {
        MapSort("id", a => a.Id);
        MapSort("street", a => a.Street);
        MapSort("city", a => a.City);
        MapSort("state", a => a.State);
        MapSort("zipCode", a => a.ZipCode);
        MapSort("country", a => a.Country);
        MapSort("type", a => a.Type);
        SetDefaultSort("id");
    }
}

public class AddressSearchConfiguration : SearchConfiguration<Domain.Address>
{
    protected override void Configure()
    {
        MapSearchField<string>("street", a => a.Street);
        MapSearchField<string>("city", a => a.City);
        MapSearchField<string>("state", a => a.State);
        MapSearchField<string>("zipCode", a => a.ZipCode);
        MapSearchField<string>("country", a => a.Country);
    }
}

public class AddressFilterConfiguration : FilterConfiguration<Domain.Address>
{
    protected override void Configure()
    {
        MapFilter("street", a => a.Street)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("city", a => a.City)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("state", a => a.State)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("zipCode", a => a.ZipCode)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();
        
        MapFilter("country", a => a.Country)
            .AllowOperators(
                FilterOperator.Contains,
                FilterOperator.Equal,
                FilterOperator.Contains,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith)
            .AllowStringOperators();

        MapFilter("type", a => a.Type)
            .AllowOperators(
                FilterOperator.Equal, 
                FilterOperator.In);
    }
}