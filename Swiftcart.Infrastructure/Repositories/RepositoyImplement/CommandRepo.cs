using SwiftCart.Core.Interfaces.IRepos;
using SwiftCart.Infrastructure.Persistence;

namespace SwiftCart.Infrastructure.Repositories.RepositoyImplement
{
    public class CommandRepo<T>(AppDBContext _context) : ICommandRepo<T> where T : class
    {
        public async Task AddAsync(T entity) =>
            await _context.Set<T>().AddAsync(entity);

        public async Task AddRangeAsync(IEnumerable<T> entities) =>
            await _context.Set<T>().AddRangeAsync(entities);

        public void DeleteAsync(T entity) =>
            _context.Set<T>().Remove(entity);

        public async Task DeleteByIdAsync(string id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
            }
        }

        public void DeleteRangeAsync(IEnumerable<T> entities) =>
            _context.Set<T>().RemoveRange(entities);

        public void UpdateAsync(T entity) =>
            _context.Set<T>().Update(entity);
    }
}
