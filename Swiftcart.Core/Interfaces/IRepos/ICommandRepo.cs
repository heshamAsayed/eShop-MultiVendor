namespace SwiftCart.Core.Interfaces.IRepos
{
    public interface ICommandRepo<T> where T : class
    {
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
