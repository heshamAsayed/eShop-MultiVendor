//using AutoMapper;
//using SwiftCart.Application.DTOs.Carts;
//using SwiftCart.Application.DTOs.Identity;
//using SwiftCart.Application.DTOs.Product;
//using SwiftCart.Application.DTOs.Response;
//using SwiftCart.Application.Exceptions;
//using SwiftCart.Application.Services.Interfaces.CartServices;
//using SwiftCart.Core.Entities.Carts;
//using SwiftCart.Core.Entities.Identity;
//using SwiftCart.Core.Entities.Products;
//using SwiftCart.Core.Interfaces;

//namespace SwiftCart.Application.Services.Implementation.CartServices
//{
//    public class CartService(IUnitOfWork _unitOfWork, IMapper _mapper) : ICartService
//    {
//        public async Task<ServiceResponse<GetCartDto>> AddItem(GetProduct product, GetUser userDto)
//        {
//            var user = (await _unitOfWork.users.GetAllWithIncludesAsync(u => u.Cart)).
//                     FirstOrDefault(u => u.Id == userDto.Id);
//            var cart = user.Cart ?? new Cart(_mapper.Map<ApplicationUser>(user));

//            cart.AddItem(_mapper.Map<Product>(product));
//            await _unitOfWork.Carts.AddAsync(cart);
//            int result = await _unitOfWork.CommitChangeAsync();

//            return result > 0 ?
//                new ServiceResponse<GetCartDto>
//                { Message = "Cart Item Saved ", Data = _mapper.Map<GetCartDto>(cart) } :
//                new ServiceResponse<GetCartDto>
//                { IsSuccess = false, Message = " Item Can't saved ", Data = null };
//        }

//        public async Task<ServiceResponse<GetCartItemDto>> DecreaseQunatity(int number, GetCartItemDto cartItemDto)
//        {
//            var cartItem = await _unitOfWork.CartItems.GetByIDAsync(cartItemDto.CartId);
//            if (cartItem == null)
//                return ServiceResponse<GetCartItemDto>.Failure("The product not found in carts");
//            if (number < 0)
//                throw new ArgumentOutOfRangeException("the number shout be postive");
//            cartItem.DecreaseQuantity(number);
//            var result = await _unitOfWork.CommitChangeAsync();
//            return result > 0 ?
//               new ServiceResponse<GetCartItemDto>
//               { Message = "Cart Item Saved ", Data = _mapper.Map<GetCartItemDto>(cartItem) } :
//               new ServiceResponse<GetCartItemDto>
//               { IsSuccess = false, Message = " Item Can't saved ", Data = null };
//        }


//        public async Task<ServiceResponse<bool>> DeleteItem(GetProduct product, GetCartDto cartDto)
//        {
//            var cart = _mapper.Map<Cart>(await _unitOfWork.Carts.GetByIDAsync(cartDto.Id));
//            if (cart == null)
//                throw new ProdcutNotFoundException("the product not found");
//            cart.DeleteItem(_mapper.Map<Product>(product));
//            var result = await _unitOfWork.CommitChangeAsync();

//            var cartItem = (await _unitOfWork.Carts.GetAllWithIncludesAsync(c => c.Items))
//                .FirstOrDefault(c => c.Id == cartDto.Id);
//            return result > 0 ?
//               ServiceResponse<bool>.Success(true, "item deleted") :
//               ServiceResponse<bool>.Failure(" Item Can't deleted ");
//        }

//        public async Task<ServiceResponse<IEnumerable<GetCartItemDto>>> GetCartItems(string userId)
//        {
//            var user = (await _unitOfWork.users.GetAllWithIncludesAsync(u => u.Cart, u => u.Cart.Items))
//                .FirstOrDefault(u => u.Id == userId);

//            if (user == null)
//                return ServiceResponse<IEnumerable<GetCartItemDto>>.Failure("User not found");

//            var cart = user.Cart;
//            if (cart == null)
//                return ServiceResponse<IEnumerable<GetCartItemDto>>.Success(new List<GetCartItemDto>(), "Cart is empty");

//            return ServiceResponse<IEnumerable<GetCartItemDto>>.Success(
//                _mapper.Map<IEnumerable<GetCartItemDto>>(cart.Items),
//                "All Items Retrieved");
//        }

//        public async Task<ServiceResponse<GetCartItemDto>> IncreaseQunatity(int number, GetCartItemDto cartItemDto)
//        {
//            var cartItem = await _unitOfWork.CartItems.GetByIDAsync(cartItemDto.CartId);
//            if (cartItem == null)
//                return ServiceResponse<GetCartItemDto>.Failure("The product not found in carts");
//            if (number < 0)
//                throw new ArgumentOutOfRangeException("the number shout be postive");
//            cartItem.IncreaseQuantity(number);
//            var result = await _unitOfWork.CommitChangeAsync();
//            return result > 0 ?
//               new ServiceResponse<GetCartItemDto>
//               { Message = "Cart Item Saved ", Data = _mapper.Map<GetCartItemDto>(cartItem) } :
//               new ServiceResponse<GetCartItemDto>
//               { IsSuccess = false, Message = " Item Can't saved ", Data = null };
//        }
//    }
//}
