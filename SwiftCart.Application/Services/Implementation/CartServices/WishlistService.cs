using AutoMapper;
using Microsoft.AspNetCore.Identity;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.DTOs.WishLists;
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

        public async Task<ServiceResponse<IEnumerable<GetWishlistProductDto>>> GetWishlistItems(string userId)
        {
            try
            {
                var wishlist = await GetOrCreateWishlist(userId);

                if (wishlist == null || wishlist.Products == null || !wishlist.Products.Any())
                    return ServiceResponse<IEnumerable<GetWishlistProductDto>>.Success(
                        new List<GetWishlistProductDto>(), 
                        "Wishlist is empty");

                var mappedProducts = _mapper.Map<IEnumerable<GetWishlistProductDto>>(wishlist.Products);

                return ServiceResponse<IEnumerable<GetWishlistProductDto>>.Success(
                    mappedProducts, 
                    "Wishlist items retrieved successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<IEnumerable<GetWishlistProductDto>>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<GetWishlistDto>> AddItem(GetProduct product, string userId)
        {
            try
            {
                var result = await AddProduct(product, new GetUser { Id = userId });

                if (!result.IsSuccess)
                    return ServiceResponse<GetWishlistDto>.Failure(result.Message);

                var wishlist = await GetOrCreateWishlist(userId);
                var mappedWishlist = _mapper.Map<GetWishlistDto>(wishlist);

                return ServiceResponse<GetWishlistDto>.Success(mappedWishlist, "Item added successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetWishlistDto>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> DeleteItem(GetProduct product, GetWishlistDto wishlist)
        {
            try
            {
                var user = new GetUser { Id = wishlist.UserId };
                return await DeleteProduct(product, user);
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }

        //public Task<ServiceResponse<bool>> GetAllProducts(string userId)
        //{
        //    throw new NotImplementedException();
        //}


        // ✅ NEW: Wishlist مشروط بـ Stock == 0
        // لو الـ Stock > 0 يرجع error واضحة "المنتج متاح، أضفه للكارت"
        public async Task<ServiceResponse<GetWishlistDto>> AddToWishlistWithStockCheckAsync(string productId, string userId)
        {
            try
            {
                if (string.IsNullOrEmpty(productId))
                    return ServiceResponse<GetWishlistDto>.Failure("Product ID is required");

                if (string.IsNullOrEmpty(userId))
                    return ServiceResponse<GetWishlistDto>.Failure("User ID is required");

                // ✅ جيب المنتج وتحقق من الـ Stock
                var product = await _unitOfWork.Products.GetByIDAsync(productId);
                if (product == null)
                    return ServiceResponse<GetWishlistDto>.Failure("Product not found");

                // ✅ Business Rule: لو الـ Stock > 0 ارفض الإضافة للـ Wishlist
                if (product.Stock > 0)
                    return ServiceResponse<GetWishlistDto>.Failure(
                        $"المنتج '{product.Name}' متاح في المخزون. أضفه للكارت بدلاً من ذلك.");

                // ✅ الـ Stock == 0: يُسمح بالإضافة للـ Wishlist
                var productDto = new GetProduct { Id = productId };
                var userDto = new GetUser { Id = userId };

                var addResult = await AddProduct(productDto, userDto);
                if (!addResult.IsSuccess)
                    return ServiceResponse<GetWishlistDto>.Failure(addResult.Message);

                var wishlist = await GetOrCreateWishlist(userId);
                return ServiceResponse<GetWishlistDto>.Success(
                    _mapper.Map<GetWishlistDto>(wishlist),
                    $"تمت إضافة المنتج '{product.Name}' لقائمة الأمنيات. ستُنبَّه عند توفره.");
            }
            catch (Exception ex)
            {
                return ServiceResponse<GetWishlistDto>.Failure($"Error: {ex.Message}");
            }
        }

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

