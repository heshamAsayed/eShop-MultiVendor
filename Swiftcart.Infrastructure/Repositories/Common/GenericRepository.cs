using Microsoft.EntityFrameworkCore;
using SwiftCart.Core.Interfaces;
using SwiftCart.Infrastructure.Excpetions;
using SwiftCart.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace SwiftCart.Infrastructure.Repositories.Common
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDBContext _context;
        public GenericRepository(AppDBContext context)
        {
            _context = context ?? throw new DbErrorException("Database Is not work");
        }
        // Query 
        public async Task<IEnumerable<T>?> GetAllAsync() =>
           await _context.Set<T>().AsNoTracking().ToListAsync();

        public async Task<T?> GetByIDAsync(string id) =>
            await _context.Set<T>().FindAsync(id);

        public async Task<IEnumerable<T>?> GetByPropertyAsync(string property, string value)
        {
            if (string.IsNullOrWhiteSpace(property) || string.IsNullOrWhiteSpace(value))
                return Enumerable.Empty<T>();

            var parameter = Expression.Parameter(typeof(T), "entity");
            var propertyExpression = Expression.Property(parameter, ToTitleCase(property));
            var constant = Expression.Constant($"%{value}%");

            var likeMethod = typeof(DbFunctionsExtensions).GetMethod(
                nameof(DbFunctionsExtensions.Like),
                new[] { typeof(DbFunctions), typeof(string), typeof(string) });

            var likeExpression = Expression.Call(
                likeMethod!,
                Expression.Constant(EF.Functions),
                propertyExpression,
                constant);

            var lambda = Expression.Lambda<Func<T, bool>>(likeExpression, parameter);

            return await _context.Set<T>()
                                 .AsNoTracking()
                                 .Where(lambda)
                                 .ToListAsync();

        }
        public async Task<IEnumerable<T>?> GetAllWithIncludesAsync
            (params Expression<Func<T, object>>[] includes)
        {
            var query = _context.Set<T>().AsNoTracking();
            if (includes != null && includes.Length != 0)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.ToListAsync();

        }

        private string ToTitleCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            return char.ToUpper(input[0]) + input.Substring(1).ToLower().Trim();
        }
        // Command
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



        public async Task<IEnumerable<T>?> GetAllWithQueryAsync(Func<IQueryable<T>, IQueryable<T>> queryFunc)
        {
            var query = _context.Set<T>().AsNoTracking();
            query = queryFunc(query);
            return await query.ToListAsync();
        }
    }



}
