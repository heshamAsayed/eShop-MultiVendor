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
            CreateMap<SwiftCart.Application.DTOs.Product.GetProduct, SwiftCart.Models.Product.GetProducts>()
                .ForMember(dest => dest.Rate, opt => opt.MapFrom(src => (int)System.Math.Round(src.AverageRating)))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.AverageRating))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CategoryName))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.SellerName))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.CreateAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.ProductItems, opt => opt.MapFrom(src => src.ProductItems))
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews));

            CreateMap<SwiftCart.Models.Product.GetProducts, SwiftCart.Application.DTOs.Product.GetProduct>()
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.AverageRating))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreateAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.ProductItems, opt => opt.MapFrom(src => src.ProductItems))
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews));

            CreateMap<SwiftCart.Application.DTOs.Product.GetProductItemDto, SwiftCart.Models.Products.GetProductItemModel>().ReverseMap();

            CreateMap<SwiftCart.Application.DTOs.Product.GetSpecificationsDto, SwiftCart.Models.Products.GetSpecificationsModel>().ReverseMap();

            // Review Mappings (DTO ↔ Model)
            CreateMap<SwiftCart.Application.DTOs.Product.GetReviewDto, SwiftCart.Models.Reviews.GetReviewModel>().ReverseMap();
            CreateMap<SwiftCart.Application.DTOs.Product.GetReviewReplyDto, SwiftCart.Models.Reviews.GetReviewReplyModel>().ReverseMap();

            // Category Mappings
            CreateMap<SwiftCart.Application.DTOs.Category.GetCategory, SwiftCart.Models.Category.GetCategories>().ReverseMap();
        }
    }
}
