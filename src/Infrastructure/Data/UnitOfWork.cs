using CRN.ProductApi.Application.Interfaces;
using CRN.ProductApi.Infrastructure.Data.Repositories;

namespace CRN.ProductApi.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Products = new ProductRepository(_context);
        Items = new ItemRepository(_context);
    }

    public IProductRepository Products { get; }
    public IItemRepository Items { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
