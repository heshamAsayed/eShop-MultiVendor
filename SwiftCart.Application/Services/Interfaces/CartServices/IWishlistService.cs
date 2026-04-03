using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwiftCart.Application.Services.Interfaces.CartServices
{
    public interface IWishlistService
    {
        Task<ServiceResponse<bool>> AddProduct(GetProduct product,GetUser user);
        Task<ServiceResponse<bool>> DeleteProduct(GetProduct product, GetUser user);
        Task<ServiceResponse<bool>> CheckProduct(GetProduct product, GetUser user) ;
        // Using singlr after soon
        //Task<ServiceResponse<bool>> GetAllProducts(string userId);
    }
}
