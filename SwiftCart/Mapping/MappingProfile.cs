using AutoMapper;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Application.DTOs.Offers;
using SwiftCart.Application.DTOs.Subscribes;
using SwiftCart.Models.Category;
using SwiftCart.Models.Product;
using SwiftCart.Models.Identity;
using SwiftCart.Models.Orders;
using SwiftCart.Models.Carts;
using SwiftCart.Models.Reviews;
using SwiftCart.Models.WishLists;
using SwiftCart.Models.Offers;
using SwiftCart.Models.Subscribes;
using SwiftCart.Models.Products;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Products;
using CategoryDto = SwiftCart.Application.DTOs.Category.UpdateCategory;
using CategoryModel = SwiftCart.Models.Category.UpdateCategory;
using AuthResponseDto = SwiftCart.Application.DTOs.Identity.AuthResponse;
using AuthResponseModel = SwiftCart.Models.Identity.AuthResponse;

namespace SwiftCart.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ============================================
            // CATEGORY MAPPINGS
            // ============================================
            CreateMap<Category, GetCategory>().ReverseMap();
            CreateMap<GetCategories, GetCategory>().ReverseMap();
            CreateMap<AddCategory, CreateCategory>().ReverseMap();
            CreateMap<CategoryModel, CategoryDto>().ReverseMap();

            // ============================================
            // PRODUCT MAPPINGS
            // ============================================
            CreateMap<GetProducts, GetProduct>().ReverseMap();
            CreateMap<AddProduct, CreateProduct>().ReverseMap();
            CreateMap<EditProduct, UpdateProduct>().ReverseMap();
            CreateMap<CreateProductItemModel, CreateProductItemModel>().ReverseMap();
            CreateMap<UpdateProductItemModel, UpdateProductItemModel>().ReverseMap();
            CreateMap<GetProductItemModel, GetProductItemModel>().ReverseMap();
            CreateMap<CreateSpecificationsModel, CreateSpecificationsModel>().ReverseMap();
            CreateMap<UpdateSpecificationsModel, UpdateSpecificationsModel>().ReverseMap();
            CreateMap<GetSpecificationsModel, GetSpecificationsModel>().ReverseMap();
            CreateMap<Product, GetProduct>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Vendor.User.UserName))
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.MapFrom(src => src.Thumbnail.ResourceURL))
                .ReverseMap();

            // ============================================
            // IDENTITY MAPPINGS
            // ============================================
            CreateMap<RegisterModel, RegisterDto>().ReverseMap();
            CreateMap<LoginModel, LoginUserDto>().ReverseMap();
            CreateMap<GetUserModel, GetUser>().ReverseMap();

            // ============================================
            // ORDER MAPPINGS
            // ============================================
            CreateMap<CreateOrderModel, CreateOrderDto>().ReverseMap();
            CreateMap<GetOrderModel, GetOrderDto>().ReverseMap();
            CreateMap<GetOrderItemModel, GetOrderItemDto>().ReverseMap();

            // ============================================
            // CART MAPPINGS
            // ============================================
            CreateMap<CreateCartModel, CreateCartDto>().ReverseMap();
            CreateMap<UpdateCartModel, UpdateCartDto>().ReverseMap();
            CreateMap<GetCartModel, GetCartDto>().ReverseMap();
            CreateMap<CreateCartItemModel, CreateCartItemDto>().ReverseMap();
            CreateMap<UpdateCartItemModel, UpdateCartItemDto>().ReverseMap();
            CreateMap<GetCartItemModel, GetCartItemDto>().ReverseMap();

            // ============================================
            // WISHLIST MAPPINGS
            // ============================================
            CreateMap<CreateWishlistModel, CreateWishlistDto>().ReverseMap();
            CreateMap<UpdateWishlistModel, UpdateWishlistDto>().ReverseMap();
            CreateMap<GetWishlistModel, GetWishlistDto>().ReverseMap();
            CreateMap<GetWishlistProductModel, GetWishlistProductDto>().ReverseMap();

            // ============================================
            // REVIEW MAPPINGS
            // ============================================
            CreateMap<CreateReviewModel, CreateReviewDto>().ReverseMap();
            CreateMap<UpdateReviewModel, UpdateReviewDto>().ReverseMap();
            CreateMap<GetReviewModel, GetReviewDto>().ReverseMap();

            // ============================================
            // OFFER MAPPINGS
            // ============================================
            CreateMap<CreateOfferModel, CreateOfferDto>().ReverseMap();
            CreateMap<UpdateOfferModel, UpdateOfferDto>().ReverseMap();
            CreateMap<GetOfferModel, GetOfferDto>().ReverseMap();

            // ============================================
            // SUBSCRIBE MAPPINGS
            // ============================================
            CreateMap<CreateSubscribeModel, CreateSubscribeDto>().ReverseMap();
            CreateMap<UpdateSubscribeModel, UpdateSubscribeDto>().ReverseMap();
            CreateMap<GetSubscribeModel, GetSubscribeDto>().ReverseMap();

            // ============================================
            // AUTH MAPPINGS
            // ============================================
            CreateMap<AuthResponseModel, AuthResponseDto>().ReverseMap();

            CreateMap<AuthResponseModel, AuthResponseDto>().ReverseMap();

            // ============================================
            // ORDER MAPPINGS
            // ============================================
            CreateMap<CreateOrderModel, CreateOrderDto>().ReverseMap();
            CreateMap<GetOrderModel, GetOrderDto>().ReverseMap();
            CreateMap<UpdateOrderModel, UpdateOrderDto>().ReverseMap();
            CreateMap<CreateOrderItemModel, CreateOrderItemDto>().ReverseMap();
            CreateMap<GetOrderItemModel, GetOrderItemDto>().ReverseMap();

            // ============================================
            // CART MAPPINGS
            // ============================================
            CreateMap<CreateCartModel, CreateCartDto>().ReverseMap();
            CreateMap<GetCartModel, GetCartDto>().ReverseMap();
            CreateMap<UpdateCartModel, UpdateCartDto>().ReverseMap();
            CreateMap<CreateCartItemModel, CreateCartItemDto>().ReverseMap();
            CreateMap<GetCartItemModel, GetCartItemDto>().ReverseMap();
            CreateMap<UpdateCartItemModel, UpdateCartItemDto>().ReverseMap();

            // ============================================
            // REVIEW MAPPINGS
            // ============================================
            CreateMap<CreateReviewModel, CreateReviewDto>().ReverseMap();
            CreateMap<GetReviewModel, GetReviewDto>().ReverseMap();
            CreateMap<UpdateReviewModel, UpdateReviewDto>().ReverseMap();

            // ============================================
            // WISHLIST MAPPINGS
            // ============================================
            CreateMap<CreateWishlistModel, CreateWishlistDto>().ReverseMap();
            CreateMap<GetWishlistModel, GetWishlistDto>().ReverseMap();
            CreateMap<GetWishlistProductModel, GetWishlistProductDto>().ReverseMap();
            CreateMap<UpdateWishlistModel, UpdateWishlistDto>().ReverseMap();

            // ============================================
            // OFFER MAPPINGS
            // ============================================
            CreateMap<CreateOfferModel, CreateOfferDto>().ReverseMap();
            CreateMap<GetOfferModel, GetOfferDto>().ReverseMap();
            CreateMap<UpdateOfferModel, UpdateOfferDto>().ReverseMap();

            // ============================================
            // SUBSCRIBE MAPPINGS
            // ============================================
            CreateMap<CreateSubscribeModel, CreateSubscribeDto>().ReverseMap();
            CreateMap<GetSubscribeModel, GetSubscribeDto>().ReverseMap();
            CreateMap<UpdateSubscribeModel, UpdateSubscribeDto>().ReverseMap();

            // ============================================
            // PRODUCT ITEM MAPPINGS
            // ============================================
            CreateMap<CreateProductItemModel, CreateProductItemDto>().ReverseMap();
            CreateMap<GetProductItemModel, GetProductItemDto>().ReverseMap();
            CreateMap<UpdateProductItemModel, UpdateProductItemDto>().ReverseMap();
            CreateMap<CreateSpecificationsModel, CreateSpecificationsDto>().ReverseMap();
            CreateMap<GetSpecificationsModel, GetSpecificationsDto>().ReverseMap();
            CreateMap<UpdateSpecificationsModel, UpdateSpecificationsDto>().ReverseMap();
        }
    }
}
