using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MS.Domain.Common;

namespace MS.Infrastructure.EFCore.Repositories;

public class GenericRepository<TKey, T> : IGenericRepository<TKey, T> where T : class
{
    private readonly ApplicationDbContext _context;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public async Task<bool> ExistsAscync(params Expression<Func<T, bool>>[] predicates)
    {
        var query = _context.Set<T>().AsQueryable();
        foreach (var predicate in predicates)
            query = query.Where(predicate);
        return await query.AnyAsync();
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T> GetByIdAsync(TKey id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public void Update(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
    }
    public void Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
