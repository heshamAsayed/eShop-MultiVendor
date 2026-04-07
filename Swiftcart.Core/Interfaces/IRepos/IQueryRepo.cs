using System.Linq.Expressions;

namespace SwiftCart.Core.Interfaces.IRepos
{
    public interface IQueryRepo<T> where T : class
    {
        // Query 
        Task<IEnumerable<T>?> GetAllAsync();
        Task<T?> GetByIDAsync(string id);
        Task<IEnumerable<T>?> GetByPropertyAsync(string property, string value);
        Task<IEnumerable<T>?> GetAllWithIncludesAsync(params Expression<Func<T, object>>[] includes);

    }
}
