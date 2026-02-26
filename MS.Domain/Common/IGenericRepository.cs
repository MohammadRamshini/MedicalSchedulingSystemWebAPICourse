using System.Linq.Expressions;

namespace MS.Domain.Common;

public interface IGenericRepository<in TKey, T> where T : class
{
    Task CreateAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<T> GetByIdAsync(TKey id);
    Task<List<T>> GetAllAsync();
    Task<bool> ExistsAscync(params Expression<Func<T, bool>>[] predicates);
    Task SaveChangesAsync();
}
