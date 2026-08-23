using CRN.ProductApi.Application.DTOs;

namespace CRN.ProductApi.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetAllAsync(int page, int pageSize);
    Task<ProductDto> GetByIdAsync(int id);
    Task<List<ItemDto>> GetItemsForProductAsync(int productId);
    Task<ProductDto> CreateAsync(CreateProductDto dto, string performedBy);
    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string performedBy);
    Task DeleteAsync(int id);
}
