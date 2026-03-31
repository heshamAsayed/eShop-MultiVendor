using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;
using SwiftCart.Infrastructure.Persistence;

namespace SwiftCart.Infrastructure.Repositories.Common
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _context;
        public IGenericRepository<Product> Products { get; }

        public IGenericRepository<Category> Categories { get; }


        public UnitOfWork(AppDBContext context)
        {
            _context = context;
            Products = new GenericRepository<Product>(context);
            Categories = new GenericRepository<Category>(context);
        }

        public async Task<int> CommitChangeAsync()
        {
            int result = await _context.SaveChangesAsync();
            Dispose();
            return result;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
