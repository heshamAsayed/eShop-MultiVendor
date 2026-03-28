using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwiftCart.Core.Interfaces
{
    public interface IUnitOfWork 
    {
        IGenericRepository<Product> Products { get; }
        IGenericRepository<Category> Categories { get; }


        Task<int> CommitChangeAsync();

    }
}
