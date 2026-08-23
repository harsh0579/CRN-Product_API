using CRN.ProductApi.Application.Interfaces;
using CRN.ProductApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRN.ProductApi.Infrastructure.Data.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Product?> GetByIdWithItemsAsync(int id)
    {
        return await Context.Products
            .AsNoTracking()
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
