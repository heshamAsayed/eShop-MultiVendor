using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.WishList;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.CartServices
{
    public class WishlistService(IUnitOfWork _unitOfWork,
        IMapper _mapper,
        UserManager<ApplicationUser> _userManager) : IWishlistService
    {
        public async Task<ServiceResponse<bool>> AddProduct(GetProduct product, GetUser user)
        {
            var wishlist = await GetOrCreateWishlist(user.Id);

            var prod = await _unitOfWork.Products.GetByIDAsync(product.Id);
            if (prod == null)
                throw new Exception("Product not found");

            wishlist.AddProduct(prod);

            var result = await _unitOfWork.CommitChangeAsync();

            return result > 0
                ? new ServiceResponse<bool> { Data = true, Message = "Added" }
                : new ServiceResponse<bool> { IsSuccess = false, Message = "Failed" };
        }

        public async Task<ServiceResponse<bool>> CheckProduct(GetProduct product, GetUser user)
        {
            var wishlist = await GetOrCreateWishlist(user.Id);

            var exists = wishlist.Products.FirstOrDefault(p => p.Id == product.Id);

            return exists.Stock > 0 ? new ServiceResponse<bool> { Message = "The product is available now " } :
                ServiceResponse<bool>.Failure("The product ism't available yet");
        }


        public async Task<ServiceResponse<bool>> DeleteProduct(GetProduct product, GetUser user)
        {
            var wishlist = await GetOrCreateWishlist(user.Id);

            var prod = wishlist.Products.FirstOrDefault(p => p.Id == product.Id);
            if (prod == null)
                throw new Exception("Product not in wishlist");

            wishlist.Products.Remove(prod);

            var result = await _unitOfWork.CommitChangeAsync();

            return result > 0
                ? ServiceResponse<bool>.Success(true, "Deleted")
                : ServiceResponse<bool>.Failure("Failed");
        }



        //public Task<ServiceResponse<bool>> GetAllProducts(string userId)
        //{
        //    throw new NotImplementedException();
        //}


        private async Task<Wishlist> GetOrCreateWishlist(string userId)
        {
            var user = (await _unitOfWork.users
                .GetAllWithIncludesAsync(u => u.Wishlist, u => u.Wishlist.Products))
                .FirstOrDefault(u => u.Id == userId);

            if (user == null)
                throw new Exception("User not found");

            if (user.Wishlist == null)
            {
                var wishlist = new Wishlist(user);
                await _unitOfWork.Wishlists.AddAsync(wishlist);
                return wishlist;
            }

            return user.Wishlist;
        }

    }
}
