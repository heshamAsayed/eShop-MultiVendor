using AutoMapper;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Vendor;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Models.Carts;
using SwiftCart.Models.Identity;
using SwiftCart.Models.Orders;
using SwiftCart.Models.Vendor;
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
            CreateMap<ProfileSummaryDto, UpdateUserModel>();
            CreateMap<AuthResponseModel, AuthResponse>().ReverseMap();
            CreateMap<BecomeVendorModel, BecomeVendorDto>().ReverseMap();
            CreateMap<VendorProfileDto, VendorHomeModel>();

            // Vendor dashboard (DTO ↔ Model)
            CreateMap<VendorProductRowDto, VendorProductRowModel>().ReverseMap();
            CreateMap<VendorProductRankDto, VendorProductRankModel>().ReverseMap();
            CreateMap<VendorProductStatsDto, VendorProductStatsModel>().ReverseMap();
            CreateMap<VendorOrderLineDto, VendorOrderLineModel>().ReverseMap();
            CreateMap<VendorOrderSummaryDto, VendorOrderSummaryModel>().ReverseMap();
            CreateMap<VendorActiveOrderProductDto, VendorActiveOrderProductModel>().ReverseMap();
            CreateMap<VendorOrderStatsDto, VendorOrderStatsModel>().ReverseMap();
            CreateMap<VendorDashboardDataDto, VendorDashboardModel>().ReverseMap();

            // Product Mappings
            CreateMap<SwiftCart.Application.DTOs.Product.GetProduct, SwiftCart.Models.Product.GetProducts>().ReverseMap();

            // Category Mappings
            CreateMap<SwiftCart.Application.DTOs.Category.GetCategory, SwiftCart.Models.Category.GetCategories>().ReverseMap();
        }
    }
}
