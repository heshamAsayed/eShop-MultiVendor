using Microsoft.EntityFrameworkCore;
using SwiftCart.Core.Interfaces;
using SwiftCart.Infrastructure.Excpetions;
using SwiftCart.Infrastructure.Persistence;
using System.Linq.Expressions;

namespace SwiftCart.Infrastructure.Repositories.Common
{
    public class GenericRepository<Tentity> : IGenericRepository<Tentity> where Tentity : class
    {
        private readonly AppDBContext _context;
        public GenericRepository(AppDBContext context)
        {
            _context = context ?? throw new DbErrorException("Database Is not work");
        }

        public async Task AddAsync(Tentity entity)
        {
            await _context.Set<Tentity>().AddAsync(entity);

        }

        public void DeleteAsync(Tentity entity)
        {
            _context.Set<Tentity>().Remove(entity);
        }

        public void UpdateAsync(Tentity entity)
        {
            _context.Set<Tentity>().Update(entity);
        }

        public async Task<IEnumerable<Tentity>> GetAllAsync()
        {
            return await _context.Set<Tentity>().AsNoTracking().ToListAsync();
        }

        public async Task<Tentity?> GetByIDAsync(string id)
        {
            return await _context.Set<Tentity>().FindAsync(id);
        }


        // return all element that has this name
        public async Task<IEnumerable<Tentity>?> GetAllByNameAsync(string name)
        {
            return await _context.Set<Tentity>().Where(e => EF.Property<string>(e, "Name") == name).AsNoTracking().ToListAsync();
        }

        // return First (one) element that has this name
        public async Task<Tentity?> GetFirstOrDefaultByNameAsync(string name)
        {
            return await _context.Set<Tentity>().FirstOrDefaultAsync(e => EF.Property<string>(e, "Name") == name);
        }

        // return elements with includes
        public async Task<IEnumerable<Tentity>> GetAllWithIncludesAsync(
            params Expression<Func<Tentity, object>>[] includes)
        {
            IQueryable<Tentity> query = _context.Set<Tentity>();
            foreach (var include in includes)
                query = query.Include(include);

            return await query.AsNoTracking().ToListAsync();
        }


    }
}
