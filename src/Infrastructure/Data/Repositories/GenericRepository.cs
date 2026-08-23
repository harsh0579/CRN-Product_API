using CRN.ProductApi.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CRN.ProductApi.Infrastructure.Data.Repositories;

/// <summary>
/// Shared implementation of the basic CRUD operations. Product/Item repositories
/// inherit from this and only add the queries that are specific to them.
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ApplicationDbContext Context;
    protected readonly DbSet<T> DbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await DbSet.FindAsync(id);
    }

    public virtual async Task<(List<T> Items, int TotalCount)> GetPagedAsync(int page, int pageSize)
    {
        var query = DbSet.AsNoTracking();

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public virtual async Task AddAsync(T entity)
    {
        await DbSet.AddAsync(entity);
    }

    public virtual void Update(T entity)
    {
        DbSet.Update(entity);
    }

    public virtual void Remove(T entity)
    {
        DbSet.Remove(entity);
    }
}
