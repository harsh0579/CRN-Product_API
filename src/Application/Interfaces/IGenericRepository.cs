namespace CRN.ProductApi.Application.Interfaces;

/// <summary>
/// Basic CRUD operations shared by every repository. Keeping this generic avoids
/// repeating the same boilerplate for Product and Item.
/// </summary>
public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
}
