using AutoMapper;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Response;
using SwiftCart.Application.Exceptions;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Interfaces;

namespace SwiftCart.Application.Services.Implementation.CartServices
{
    public class CartService(IUnitOfWork _unitOfWork, IMapper _mapper) : ICartService
    {
        public async Task<ServiceResponse<GetCartDto>> AddItem(GetProduct product, GetUser userDto)
        {
            var user = (await _unitOfWork.users.GetAllWithIncludesAsync(u => u.Cart)).
                     FirstOrDefault(u => u.Id == userDto.Id);
            var cart = user.Cart ?? new Cart(_mapper.Map<ApplicationUser>(user));

            cart.AddItem(_mapper.Map<Product>(product));
            await _unitOfWork.Carts.AddAsync(cart);
            int result = await _unitOfWork.CommitChangeAsync();

            return result > 0 ?
                new ServiceResponse<GetCartDto>
                { Message = "Cart Item Saved ", Data = _mapper.Map<GetCartDto>(cart) } :
                new ServiceResponse<GetCartDto>
                { IsSuccess = false, Message = " Item Can't saved ", Data = null };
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

            var cartItem = (await _unitOfWork.Carts.GetAllWithIncludesAsync(c => c.Items))
                .FirstOrDefault(c => c.Id == cartDto.Id);
            return result > 0 ?
               ServiceResponse<bool>.Success(true, "item deleted") :
               ServiceResponse<bool>.Failure(" Item Can't deleted ");
        }

        public async Task<ServiceResponse<IEnumerable<GetCartItemDto>>> GetCartItems(string userId)
        {
            var user = await _unitOfWork.users.GetByIDAsync(userId);

            if (user == null)
                return ServiceResponse<IEnumerable<GetCartItemDto>>.Failure("User not found");

            var allCarts = await _unitOfWork.Carts.GetAllAsync();
            var cart = allCarts.FirstOrDefault(c => c.User != null && c.User.Id == userId);

            if (cart == null)
                return ServiceResponse<IEnumerable<GetCartItemDto>>.Success(new List<GetCartItemDto>(), "Cart is empty");

            var cartItems = await _unitOfWork.CartItems.GetAllAsync();
            var items = cartItems.Where(ci => ci.Cart.Id == cart.Id).ToList();

            if (!items.Any())
                return ServiceResponse<IEnumerable<GetCartItemDto>>.Success(new List<GetCartItemDto>(), "Cart is empty");

            var products = await _unitOfWork.Products.GetAllAsync();

            var dtos = items.Select(i => 
            {
                var product = products.FirstOrDefault(p => p.Id == i.Product.Id);
                return new GetCartItemDto
                {
                    Id = i.Id,
                    CartId = cart.Id,
                    ProductId = product?.Id ?? string.Empty,
                    ProductName = product?.Name ?? string.Empty,
                    ProductImage = product?.ThumbnailUrl ?? string.Empty,
                    ProductPrice = product?.Price ?? 0,
                    Quantity = i.Quantity,
                    TotalPrice = (product?.Price ?? 0) * i.Quantity
                };
            }).ToList();

            return ServiceResponse<IEnumerable<GetCartItemDto>>.Success(dtos, "All Items Retrieved");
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

        public async Task<ServiceResponse<bool>> AddProduct(string userId, string productId, int quantity)
        {
            try
            {
                var user = await _unitOfWork.users.GetByIDAsync(userId);
                if (user == null)
                    return ServiceResponse<bool>.Failure("User not found");

                var product = await _unitOfWork.Products.GetByIDAsync(productId);
                if (product == null)
                    return ServiceResponse<bool>.Failure("Product not found");

                if (product.Stock < quantity)
                    return ServiceResponse<bool>.Failure("Not enough stock");

                var cartsWithUsers = await _unitOfWork.Carts.GetAllWithIncludesAsync(c => c.User);
                var cart = cartsWithUsers.FirstOrDefault(c => c.User != null && c.User.Id == userId);

                if (cart == null)
                {
                    cart = new Cart(user);
                    await _unitOfWork.Carts.AddAsync(cart);
                    await _unitOfWork.CommitChangeAsync();
                }

                cart.AddItem(product, quantity);
                await _unitOfWork.CommitChangeAsync();

                return ServiceResponse<bool>.Success(true, "Item added to cart successfully");
            }
            catch (Exception ex)
            {
                return ServiceResponse<bool>.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> UpdateItemQuantity(string itemId, int quantity)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIDAsync(itemId);
            if (cartItem == null)
                return ServiceResponse<bool>.Failure("Cart item not found");

            if (quantity <= 0)
                return await RemoveItem(itemId);

            if (cartItem.Product.Stock < quantity)
                return ServiceResponse<bool>.Failure("Not enough stock");

            int diff = quantity - cartItem.Quantity;
            if (diff > 0)
                cartItem.IncreaseQuantity(diff);
            else if (diff < 0)
                cartItem.DecreaseQuantity(-diff);

            var result = await _unitOfWork.CommitChangeAsync();

            return result > 0 
                ? ServiceResponse<bool>.Success(true, "Quantity updated") 
                : ServiceResponse<bool>.Failure("Failed to update quantity");
        }

        public async Task<ServiceResponse<bool>> RemoveItem(string itemId)
        {
            var cartItem = await _unitOfWork.CartItems.GetByIDAsync(itemId);
            if (cartItem == null)
                return ServiceResponse<bool>.Failure("Cart item not found");

            _unitOfWork.CartItems.DeleteAsync(cartItem);
            var result = await _unitOfWork.CommitChangeAsync();

            return result > 0 
                ? ServiceResponse<bool>.Success(true, "Item removed from cart") 
                : ServiceResponse<bool>.Failure("Failed to remove item");
        }
    }
}
