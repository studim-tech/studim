using Studim.Api.Common.Pagination;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetAllTypes;

public class DocumentTypeSortConfiguration : SortConfiguration<DocumentType>
{
    protected override void Configure()
    {
        MapSort("name", t => t.Name);
        MapSort("code", t => t.Code);
        MapSort("createdAt", t => t.CreatedAt);
        SetDefaultSort("name");
    }
}
