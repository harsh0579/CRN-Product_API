namespace CRN.ProductApi.Application.Interfaces;

/// <summary>
/// Groups the repositories that share one DbContext / one transaction, and exposes
/// a single SaveChangesAsync so a request only hits the database once per unit of work.
/// </summary>
public interface IUnitOfWork
{
    IProductRepository Products { get; }
    IItemRepository Items { get; }

    Task<int> SaveChangesAsync();
}
