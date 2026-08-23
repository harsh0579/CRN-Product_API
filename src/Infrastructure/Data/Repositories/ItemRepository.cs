using CRN.ProductApi.Application.Interfaces;
using CRN.ProductApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRN.ProductApi.Infrastructure.Data.Repositories;

public class ItemRepository : GenericRepository<Item>, IItemRepository
{
    public ItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Item>> GetByProductIdAsync(int productId)
    {
        return await Context.Items
            .AsNoTracking()
            .Where(i => i.ProductId == productId)
            .ToListAsync();
    }

    public async Task<bool> ProductExistsAsync(int productId)
    {
        return await Context.Products.AnyAsync(p => p.Id == productId);
    }
}
