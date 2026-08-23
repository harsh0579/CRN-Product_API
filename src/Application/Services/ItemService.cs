using CRN.ProductApi.Application.DTOs;
using CRN.ProductApi.Application.Interfaces;
using CRN.ProductApi.Application.Mapping;
using CRN.ProductApi.Domain.Entities;
using CRN.ProductApi.Domain.Exceptions;

namespace CRN.ProductApi.Application.Services;

public class ItemService : IItemService
{
    private readonly IUnitOfWork _unitOfWork;

    public ItemService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ItemDto>> GetAllAsync(int page, int pageSize)
    {
        var (items, totalCount) = await _unitOfWork.Items.GetPagedAsync(page, pageSize);

        return new PagedResult<ItemDto>
        {
            Items = items.Select(i => i.ToDto()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ItemDto> GetByIdAsync(int id)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Item), id);

        return item.ToDto();
    }

    public async Task<ItemDto> CreateAsync(CreateItemDto dto)
    {
        var productExists = await _unitOfWork.Items.ProductExistsAsync(dto.ProductId);
        if (!productExists)
        {
            throw new NotFoundException(nameof(Product), dto.ProductId);
        }

        var item = new Item
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity
        };

        await _unitOfWork.Items.AddAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return item.ToDto();
    }

    public async Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Item), id);

        item.Quantity = dto.Quantity;

        _unitOfWork.Items.Update(item);
        await _unitOfWork.SaveChangesAsync();

        return item.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var item = await _unitOfWork.Items.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Item), id);

        _unitOfWork.Items.Remove(item);
        await _unitOfWork.SaveChangesAsync();
    }
}
