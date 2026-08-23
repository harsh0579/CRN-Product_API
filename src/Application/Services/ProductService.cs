using CRN.ProductApi.Application.DTOs;
using CRN.ProductApi.Application.Interfaces;
using CRN.ProductApi.Application.Mapping;
using CRN.ProductApi.Domain.Entities;
using CRN.ProductApi.Domain.Exceptions;

namespace CRN.ProductApi.Application.Services;

/// <summary>
/// Business logic for products. Controllers stay thin and only talk to this service;
/// this service is the only thing that talks to the unit of work / repositories.
/// </summary>
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ProductDto>> GetAllAsync(int page, int pageSize)
    {
        var (products, totalCount) = await _unitOfWork.Products.GetPagedAsync(page, pageSize);

        return new PagedResult<ProductDto>
        {
            Items = products.Select(p => p.ToDto()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdWithItemsAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);

        return product.ToDto();
    }

    public async Task<List<ItemDto>> GetItemsForProductAsync(int productId)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId)
            ?? throw new NotFoundException(nameof(Product), productId);

        var items = await _unitOfWork.Items.GetByProductIdAsync(product.Id);
        return items.Select(i => i.ToDto()).ToList();
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, string performedBy)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            CreatedBy = performedBy,
            CreatedOn = DateTime.UtcNow
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return product.ToDto();
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string performedBy)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);

        product.ProductName = dto.ProductName;
        product.ModifiedBy = performedBy;
        product.ModifiedOn = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return product.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(Product), id);

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync();
    }
}
