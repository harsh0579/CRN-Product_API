using CRN.ProductApi.Domain.Entities;

namespace CRN.ProductApi.Application.Interfaces;

public interface IItemRepository : IGenericRepository<Item>
{
    /// <summary>Gets every item that belongs to the given product.</summary>
    Task<List<Item>> GetByProductIdAsync(int productId);

    Task<bool> ProductExistsAsync(int productId);
}
