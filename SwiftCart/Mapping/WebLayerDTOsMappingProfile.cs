using AutoMapper;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Models.Carts;
using SwiftCart.Models.Identity;
using SwiftCart.Models.Orders;
using SwiftCart.Models.WishLists;

namespace SwiftCart.Mapping
{
    /// <summary>
    /// Mappings between Web Layer DTOs and Application Layer DTOs
    /// </summary>
    public class WebLayerDTOsMappingProfile : Profile
    {
        public WebLayerDTOsMappingProfile()
        {
            // Cart Mappings
            CreateMap<GetCartDto, GetCartModel>().ReverseMap();
            CreateMap<GetCartItemDto, GetCartItemModel>().ReverseMap();
            CreateMap<CreateCartItemModel, CreateCartItemDto>().ReverseMap();
            CreateMap<UpdateCartItemModel, UpdateCartItemDto>().ReverseMap();
            CreateMap<RemoveCartItemModel, RemoveCartItemRequest>().ReverseMap();
            CreateMap<UpdateCartItemModel, GetCartItemDto>();
            // Wishlist Mappings
            CreateMap<GetWishlistDto, GetWishlistModel>().ReverseMap();
            CreateMap<GetWishlistProductDto, GetWishlistProductModel>().ReverseMap();
            CreateMap<AddWishlistProductModel, AddWishlistProductRequest>().ReverseMap();
            CreateMap<RemoveWishlistProductModel, AddWishlistProductRequest>().ReverseMap();

            // Order Mappings
            CreateMap<GetOrderDto, GetOrderModel>().ReverseMap();
            CreateMap<GetOrderItemDto, GetOrderItemModel>().ReverseMap();
            CreateMap<CreateOrderModel, CreateOrderDto>().ReverseMap();
            CreateMap<CreateOrderItemModel, CreateOrderItemDto>().ReverseMap();

            // Identity Mappings
            CreateMap<LoginModel, LoginUserDto>().ReverseMap();
            CreateMap<RegisterModel, RegisterDto>().ReverseMap();
            CreateMap<ChangePasswordModel, ChangePasswordDto>().ReverseMap();
            CreateMap<UpdateUserModel, UpdateUserDto>().ReverseMap();
            CreateMap<AuthResponseModel, AuthResponse>().ReverseMap();
        }
    }
}
