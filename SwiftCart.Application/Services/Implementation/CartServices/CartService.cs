using AutoMapper;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Exceptions;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.CartServices
{
    public class CartService(IUnitOfWork _unitOfWork, IMapper _mapper) : ICartService
    {
        public async Task<ServiceResponse<GetCartDto>> AddItem(GetProduct product, GetUser userDto)
        {
            try
            {
                if (product == null || string.IsNullOrEmpty(product.Id))
                    return ServiceResponse<GetCartDto>.Failure("Product is invalid");

                // ✅ جيب المنتج
                var productEntity = await _unitOfWork.Products.GetByIDAsync(product.Id);
                if (productEntity == null)
                    return ServiceResponse<GetCartDto>.Failure("Product not found");

                // ✅ جيب اليوزر مع الـ Cart مباشرةً بدل GetAllWithIncludes
                var user = await _unitOfWork.GetUserWithCartAsync(userDto.Id);
                if (user == null)
                    return ServiceResponse<GetCartDto>.Failure("User not found");

                // ✅ Initialize cart لو مش موجود
                if (user.Cart == null)
                {
                    user.Cart = new Cart(user);
                    await _unitOfWork.Carts.AddAsync(user.Cart);
                }

                // ✅ Add item
                user.Cart.AddItem(productEntity);

                int result = await _unitOfWork.CommitChangeAsync();

                return result > 0
                    ? ServiceResponse<GetCartDto>.Success(_mapper.Map<GetCartDto>(user.Cart), "Cart Item Saved")
                    : ServiceResponse<GetCartDto>.Failure("Item can't be saved");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CartService.AddItem: {ex.Message}");
                return ServiceResponse<GetCartDto>.Failure($"Error: {ex.Message}");
            }
        }
        public async Task<ServiceResponse<GetCartItemDto>> DecreaseQunatity(int number, GetCartItemDto cartItemDto)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIDAsync(cartItemDto.CartId);
            if (cartItem == null)
                return ServiceResponse<GetCartItemDto>.Failure("The product not found in carts");
            if (number < 0)
                throw new ArgumentOutOfRangeException("the number shout be postive");
            cartItem.DecreaseQuantity(number);
            var result = await _unitOfWork.CommitChangeAsync();
            return result > 0 ?
               new ServiceResponse<GetCartItemDto>
               { Message = "Cart Item Saved ", Data = _mapper.Map<GetCartItemDto>(cartItem) } :
               new ServiceResponse<GetCartItemDto>
               { IsSuccess = false, Message = " Item Can't saved ", Data = null };
        }


        public async Task<ServiceResponse<bool>> DeleteItem(GetProduct product, GetCartDto cartDto)
        {
            var cart = _mapper.Map<Cart>(await _unitOfWork.Carts.GetByIDAsync(cartDto.Id));
            if (cart == null)
                throw new ProdcutNotFoundException("the product not found");
            cart.DeleteItem(_mapper.Map<Product>(product));
            var result = await _unitOfWork.CommitChangeAsync();

            var cartItem = (await _unitOfWork.Carts.GetAllWithIncludesAsync(c => c.CartItems))
                .FirstOrDefault(c => c.Id == cartDto.Id);
            return result > 0 ?
               ServiceResponse<bool>.Success(true, "item deleted") :
               ServiceResponse<bool>.Failure(" Item Can't deleted ");
        }

        public async Task<ServiceResponse<IEnumerable<GetCartItemDto>>> GetCartItems(string userId)
        {
            var user = await _unitOfWork.GetUserWithCartAsync(userId);
            if (user == null)
                return ServiceResponse<IEnumerable<GetCartItemDto>>.Failure("User not found");

            var cart = user.Cart;
            if (cart == null)
                return ServiceResponse<IEnumerable<GetCartItemDto>>.Success(
                    new List<GetCartItemDto>(), "Cart is empty");

            return ServiceResponse<IEnumerable<GetCartItemDto>>.Success(
                _mapper.Map<IEnumerable<GetCartItemDto>>(cart.CartItems),
                "All Items Retrieved");
        }

        public async Task<ServiceResponse<GetCartItemDto>> IncreaseQunatity(int number, GetCartItemDto cartItemDto)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIDAsync(cartItemDto.CartId);
            if (cartItem == null)
                return ServiceResponse<GetCartItemDto>.Failure("The product not found in carts");
            if (number < 0)
                throw new ArgumentOutOfRangeException("the number shout be postive");
            cartItem.IncreaseQuantity(number);
            var result = await _unitOfWork.CommitChangeAsync();
            return result > 0 ?
               new ServiceResponse<GetCartItemDto>
               { Message = "Cart Item Saved ", Data = _mapper.Map<GetCartItemDto>(cartItem) } :
               new ServiceResponse<GetCartItemDto>
               { IsSuccess = false, Message = " Item Can't saved ", Data = null };
        }

        public async Task<ServiceResponse<int>> GetCartItemsCountAsync(string userId)
        {
            try
            {
                var user = await _unitOfWork.GetUserWithCartAsync(userId);
                if (user == null)
                    return ServiceResponse<int>.Failure("User not found");

                if (user.Cart == null)
                    return ServiceResponse<int>.Success(0, "Cart is empty");

                var count = user.Cart.CartItems?.Count ?? 0;
                return ServiceResponse<int>.Success(count, "Cart items count retrieved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CartService.GetCartItemsCountAsync: {ex.Message}");
                return ServiceResponse<int>.Failure($"Error retrieving cart count: {ex.Message}");
            }
        }
    }
}

