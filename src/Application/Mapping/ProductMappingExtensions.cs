using CRN.ProductApi.Application.DTOs;
using CRN.ProductApi.Domain.Entities;

namespace CRN.ProductApi.Application.Mapping;

/// <summary>
/// Plain extension-method mapping between Product entities and DTOs.
/// No AutoMapper here on purpose: for a model this small, explicit mapping is
/// just as fast to write and much easier to read/debug/explain than a mapping profile.
/// </summary>
public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            ProductName = product.ProductName,
            CreatedBy = product.CreatedBy,
            CreatedOn = product.CreatedOn,
            ModifiedBy = product.ModifiedBy,
            ModifiedOn = product.ModifiedOn,
            Items = product.Items?.Select(i => i.ToDto()).ToList() ?? new List<ItemDto>()
        };
    }
}
