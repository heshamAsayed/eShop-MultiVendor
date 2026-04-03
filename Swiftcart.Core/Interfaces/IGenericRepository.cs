using System.Linq.Expressions;

namespace SwiftCart.Core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIDAsync(string id);
        Task AddAsync(T entity);
        void DeleteAsync(T entity);
        void UpdateAsync(T entity);
        Task<IEnumerable<T>?> GetAllByNameAsync(string categoryName);
        Task<T?> GetFirstOrDefaultByNameAsync(string name);
        Task<IEnumerable<T>> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes);
    }
}
