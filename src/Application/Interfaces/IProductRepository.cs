using CRN.ProductApi.Domain.Entities;

namespace CRN.ProductApi.Application.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    /// <summary>Gets a product together with its related items, tracked-free (read-only).</summary>
    Task<Product?> GetByIdWithItemsAsync(int id);
}
