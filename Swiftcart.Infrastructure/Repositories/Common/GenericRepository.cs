using Microsoft.EntityFrameworkCore;
using SwiftCart.Core.Interfaces;
using SwiftCart.Infrastructure.Excpetions;
using SwiftCart.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<Tentity>? GetByIDAsync(Guid id)
        {
            return await _context.Set<Tentity>().FindAsync(id);
        }

    }
}
