using System.Linq.Expressions;

namespace SwiftCart.Core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        //          Query 
        Task<IEnumerable<T>?> GetAllAsync();
        Task<T?> GetByIDAsync(string id);
        Task<IEnumerable<T>?> GetByPropertyAsync(string property, string value);
        Task<IEnumerable<T>?> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>?> GetAllWithQueryAsync(Func<IQueryable<T>, IQueryable<T>> query);

        //          Command
        // Create
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);

        // Update
        void UpdateAsync(T entity);

        // Delete
        void DeleteAsync(T entity);
        Task DeleteByIdAsync(string id);
        void DeleteRangeAsync(IEnumerable<T> entities);
    }
}
