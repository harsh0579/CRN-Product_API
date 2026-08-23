using CRN.ProductApi.Application.DTOs;
using CRN.ProductApi.Domain.Entities;

namespace CRN.ProductApi.Application.Mapping;

public static class ItemMappingExtensions
{
    public static ItemDto ToDto(this Item item)
    {
        return new ItemDto
        {
            Id = item.Id,
            ProductId = item.ProductId,
            Quantity = item.Quantity
        };
    }
}
