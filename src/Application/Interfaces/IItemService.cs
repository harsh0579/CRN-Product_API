using CRN.ProductApi.Application.DTOs;

namespace CRN.ProductApi.Application.Interfaces;

public interface IItemService
{
    Task<PagedResult<ItemDto>> GetAllAsync(int page, int pageSize);
    Task<ItemDto> GetByIdAsync(int id);
    Task<ItemDto> CreateAsync(CreateItemDto dto);
    Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto);
    Task DeleteAsync(int id);
}
