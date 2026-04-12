using AutoMapper;
using System.Linq;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Auth;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Offers;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Subscribes;
using SwiftCart.Application.DTOs.Vendor;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.Products.Comments;
using SwiftCart.Models.Carts;
using SwiftCart.Models.Category;
using SwiftCart.Models.Identity;
using SwiftCart.Models.Offers;
using SwiftCart.Models.Orders;
using SwiftCart.Models.Product;
using SwiftCart.Models.Products;
using SwiftCart.Models.Reviews;
using SwiftCart.Models.Subscribes;
using SwiftCart.Models.WishLists;
using AuthResponseModel = SwiftCart.Models.Identity.AuthResponse;
using CategoryDto = SwiftCart.Application.DTOs.Category.UpdateCategory;
using CategoryModel = SwiftCart.Models.Category.UpdateCategory;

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
            CreateMap<AddProduct, CreateProduct>().ReverseMap();
            CreateMap<EditProduct, UpdateProduct>().ReverseMap();
            CreateMap<CreateProductItemModel, CreateProductItemModel>().ReverseMap();
            CreateMap<UpdateProductItemModel, UpdateProductItemModel>().ReverseMap();
            CreateMap<GetProductItemModel, GetProductItemModel>().ReverseMap();
            CreateMap<CreateSpecificationsModel, CreateSpecificationsModel>().ReverseMap();
            CreateMap<UpdateSpecificationsModel, UpdateSpecificationsModel>().ReverseMap();
            CreateMap<GetSpecificationsModel, GetSpecificationsModel>().ReverseMap();
            CreateMap<Specifications, GetSpecificationsDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SpecKey, opt => opt.MapFrom(src => src.SpecKey))
                .ForMember(dest => dest.SpecValue, opt => opt.MapFrom(src => src.SpecValue));

            CreateMap<ProductItem, GetProductItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images != null
                    ? src.Images.Where(i => i.IsImage).Select(i => i.ResourceURL).ToList()
                    : new List<string>()))
                .ForMember(dest => dest.VideoUrl, opt => opt.MapFrom(src => src.Images != null && src.Images.Any(i => !i.IsImage)
                    ? src.Images.First(i => !i.IsImage).ResourceURL
                    : null))
                .ForMember(dest => dest.Specifications, opt => opt.MapFrom(src => src.Specifications));

            CreateMap<Product, GetProduct>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category != null ? src.Category.Id : string.Empty))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : ""))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Vendor != null
                    ? (!string.IsNullOrEmpty(src.Vendor.StoreName)
                        ? src.Vendor.StoreName
                        : (src.Vendor.User != null ? src.Vendor.User.UserName ?? string.Empty : string.Empty))
                    : string.Empty))
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.MapFrom(src => src.Thumbnail != null ? src.Thumbnail.ResourceURL : ""))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Reviews != null && src.Reviews.Any()
                    ? src.Reviews.Average(r => (double)r.Rating)
                    : 0d))
                .ForMember(dest => dest.ProductItems, opt => opt.MapFrom(src => src.ProductItems != null ? src.ProductItems.ToList() : new List<ProductItem>()));

            CreateMap<Product, VendorProductRowDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.ReturnsCount, opt => opt.MapFrom(src => src.Retireved))
                .ForMember(dest => dest.ThumbnailUrl,
                    opt => opt.MapFrom(src => src.Thumbnail != null ? src.Thumbnail.ResourceURL : null));

            // ============================================
            // IDENTITY MAPPINGS
            // ============================================
            CreateMap<RegisterModel, RegisterDto>().ReverseMap();
            CreateMap<LoginModel, LoginUserDto>().ReverseMap();
            CreateMap<GetUserModel, GetUser>().ReverseMap();

            // GenerateTokenRequest mapping - FIX للـ AutoMapper error
            CreateMap<ApplicationUser, GenerateTokenRequest>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName ?? src.UserName))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Roles, opt => opt.Ignore()); // Roles will be set separately

            CreateMap<ApplicationUser, GetUser>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                //.ForMember(dest => dest.CartId, opt => opt.MapFrom(src => src.Cart != null ? src.Cart.Id : null))
                //.ForMember(dest => dest.WishlistId, opt => opt.MapFrom(src => src.Wishlist != null ? src.Wishlist.Id : null))
                .ReverseMap();

            CreateMap<VendorProfile, VendorProfileDto>()
                .ConstructUsing(src => new VendorProfileDto(
                    src.Id,
                    src.StoreName,
                    src.IsApproved,
                    src.IsRejected,
                    src.JoinedAt,
                    src.Description,
                    src.PhoneNumber,
                    src.Location));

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

            // Domain entity -> Application DTO mappings for Cart
            CreateMap<SwiftCart.Core.Entities.Carts.Cart, GetCartDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice));

            CreateMap<SwiftCart.Core.Entities.Carts.CartItem, GetCartItemDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CartId, opt => opt.MapFrom(src => src.Cart != null ? src.Cart.Id : string.Empty))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : string.Empty))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src => src.Product != null && src.Product.Thumbnail != null ? src.Product.Thumbnail.ResourceURL : string.Empty))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.ProductPrice, opt => opt.MapFrom(src => src.Product != null ? src.Product.Price : 0))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice));

            // ============================================
            // WISHLIST MAPPINGS
            // ============================================
            CreateMap<CreateWishlistModel, CreateWishlistDto>().ReverseMap();
            CreateMap<UpdateWishlistModel, UpdateWishlistDto>().ReverseMap();

            // DTO -> Model (for controllers returning to views)
            CreateMap<GetWishlistDto, GetWishlistModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products))
                .ForMember(dest => dest.IsAvailable, opt => opt.MapFrom(src => src.IsAvailable));

            CreateMap<GetWishlistModel, GetWishlistDto>().ReverseMap();
            CreateMap<GetWishlistProductModel, GetWishlistProductDto>().ReverseMap();

            // ============================================
            // REVIEW MAPPINGS
            // ============================================
            // Model <-> DTO mappings
            CreateMap<CreateReviewModel, CreateReviewDto>().ReverseMap();
            CreateMap<CreateReviewReplyModel, CreateReviewReplyDto>().ReverseMap();
            CreateMap<UpdateReviewModel, UpdateReviewDto>().ReverseMap();
            CreateMap<UpdateReviewReplyModel, UpdateReviewReplyDto>().ReverseMap();
            CreateMap<GetReviewModel, GetReviewDto>().ReverseMap();
            CreateMap<GetReviewReplyModel, GetReviewReplyDto>().ReverseMap();

            // Entity -> DTO mappings for Review
            CreateMap<SwiftCart.Core.Entities.Products.Comments.Review, GetReviewDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            // Entity -> DTO mappings for ReviewReply
            CreateMap<SwiftCart.Core.Entities.Products.Comments.ReviewReply, GetReviewReplyDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            // Entity -> Model mappings
            CreateMap<SwiftCart.Core.Entities.Products.Comments.Review, GetReviewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            CreateMap<SwiftCart.Core.Entities.Products.Comments.ReviewReply, GetReviewReplyModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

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
            // PRODUCT ITEM MAPPINGS
            // ============================================
            CreateMap<CreateProductItemModel, CreateProductItemDto>().ReverseMap();
            CreateMap<UpdateProductItemModel, UpdateProductItemDto>().ReverseMap();
            CreateMap<CreateSpecificationsModel, CreateSpecificationsDto>().ReverseMap();
            CreateMap<UpdateSpecificationsModel, UpdateSpecificationsDto>().ReverseMap();
        }
    }
}
