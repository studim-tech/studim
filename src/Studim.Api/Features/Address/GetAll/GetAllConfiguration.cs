using Studim.Api.Common.Filtering;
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

public class AddressFilterConfiguration : FilterConfiguration<Domain.Address>
{
    protected override void Configure()
    {
        MapFilter("street", a => a.Street);
        MapFilter("city", a => a.City);
        MapFilter("state", a => a.State);
        MapFilter("zipCode", a => a.ZipCode);
        MapFilter("country", a => a.Country);
        MapFilter("type", a => a.Type);
    }
}