using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.WishList;
using SwiftCart.Core.Interfaces;
using SwiftCart.Infrastructure.Persistence;

namespace SwiftCart.Infrastructure.Repositories.Common
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _context;
        public IGenericRepository<Product> Products { get; }

        public IGenericRepository<Category> Categories { get; }

        public IGenericRepository<Cart> Carts { get; }
        public IGenericRepository<CartItem> CartItems { get; }
        public IGenericRepository<ApplicationUser> users { get; }
        public IGenericRepository<Wishlist> Wishlists { get; }

        public UnitOfWork(AppDBContext context)
        {
            _context = context;
            Products = new GenericRepository<Product>(context);
            Categories = new GenericRepository<Category>(context);
            Carts = new GenericRepository<Cart>(context);
            Wishlists = new GenericRepository<Wishlist>(context);
            users = new GenericRepository<ApplicationUser>(context);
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
