using Microsoft.EntityFrameworkCore;
using SwiftCart.Core.Interfaces.IRepos;
using SwiftCart.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace SwiftCart.Infrastructure.Repositories.RepositoyImplement
{
    public class QueryRepo<T>(AppDBContext _context) : IQueryRepo<T> where T : class
    {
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
            //await _context.Set<T>().Where(entity => 
            //EF.Functions.Like(
            //    EF.Property<string>(entity, ToTitleCase(property))
            //    ,$"{value}"))
            //.ToListAsync();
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
    }
}