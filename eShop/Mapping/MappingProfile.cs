using AutoMapper;
using System.Linq;
using eShop.Application.DTOs.Carts;
using eShop.Application.DTOs.Category;
using eShop.Application.DTOs.Identity;
using eShop.Application.DTOs.Identity.Auth;
using eShop.Application.DTOs.Identity.Users;
using eShop.Application.DTOs.Identity.Vendor;
using eShop.Application.DTOs.Offers;
using eShop.Application.DTOs.Orders;
using eShop.Application.DTOs.Product;
using eShop.Application.DTOs.Subscribes;
using eShop.Application.DTOs.Vendor;
using eShop.Application.DTOs.WishLists;
using eShop.Core.Entities.Categories;
using eShop.Core.Entities.Identity;
using eShop.Core.Entities.Products;
using eShop.Core.Entities.Products.Comments;
using eShop.Models.Carts;
using eShop.Models.Category;
using eShop.Models.Identity;
using eShop.Models.Offers;
using eShop.Models.Orders;
using eShop.Models.Product;
using eShop.Models.Products;
using eShop.Models.Reviews;
using eShop.Models.Subscribes;
using eShop.Models.Vendor;
using eShop.Models.WishLists;
using AuthResponseModel = eShop.Models.Identity.AuthResponse;
using CategoryDto = eShop.Application.DTOs.Category.UpdateCategory;
using CategoryModel = eShop.Models.Category.UpdateCategory;

namespace eShop.Mapping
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
            CreateMap<GetCategory, GetCategories>().ReverseMap();

            // ============================================
            // PRODUCT MAPPINGS
            // ============================================
            CreateMap<AddProduct, CreateProduct>().ReverseMap();
            CreateMap<EditProduct, UpdateProduct>().ReverseMap();

            CreateMap<Specifications, GetSpecificationsDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SpecKey, opt => opt.MapFrom(src => src.SpecKey))
                .ForMember(dest => dest.SpecValue, opt => opt.MapFrom(src => src.SpecValue));

            CreateMap<ProductItem, GetProductItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src =>
                    src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src =>
                    src.Images != null
                        ? src.Images.Where(i => i.IsImage).Select(i => i.ResourceURL).ToList()
                        : new List<string>()))
                .ForMember(dest => dest.VideoUrl, opt => opt.MapFrom(src =>
                    src.Images != null && src.Images.Any(i => !i.IsImage)
                        ? src.Images.First(i => !i.IsImage).ResourceURL
                        : null))
                .ForMember(dest => dest.Specifications, opt => opt.MapFrom(src => src.Specifications));

            CreateMap<Product, GetProduct>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src =>
                    src.Category != null ? src.Category.Id : string.Empty))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src =>
                    src.Category != null ? src.Category.Name : ""))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src =>
                    src.Vendor != null
                        ? (!string.IsNullOrEmpty(src.Vendor.StoreName)
                            ? src.Vendor.StoreName
                            : (src.Vendor.User != null ? src.Vendor.User.UserName ?? string.Empty : string.Empty))
                        : string.Empty))
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.MapFrom(src =>
                    src.Thumbnail != null ? src.Thumbnail.ResourceURL : ""))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src =>
                    src.Reviews != null && src.Reviews.Any()
                        ? src.Reviews.Average(r => (double)r.Rating)
                        : 0d))
                .ForMember(dest => dest.ProductItems, opt => opt.MapFrom(src =>
                    src.ProductItems != null ? src.ProductItems.ToList() : new List<ProductItem>()));

            CreateMap<Product, VendorProductRowDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src =>
                    src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.ReturnsCount, opt => opt.MapFrom(src => src.Retireved))
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.MapFrom(src =>
                    src.Thumbnail != null ? src.Thumbnail.ResourceURL : null));

            // GetProduct (DTO) <-> GetProducts (Model)
            CreateMap<GetProduct, GetProducts>()
                .ForMember(dest => dest.Rate, opt => opt.MapFrom(src =>
                    (int)System.Math.Round(src.AverageRating)))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.AverageRating))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CategoryName))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.SellerName))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.CreateAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.ProductItems, opt => opt.MapFrom(src => src.ProductItems))
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews));

            CreateMap<GetProducts, GetProduct>()
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.AverageRating))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreateAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.ProductItems, opt => opt.MapFrom(src => src.ProductItems))
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews));

            CreateMap<GetProductItemDto, GetProductItemModel>().ReverseMap();
            CreateMap<GetSpecificationsDto, GetSpecificationsModel>().ReverseMap();

            // ============================================
            // PRODUCT ITEM MAPPINGS
            // ============================================
            CreateMap<CreateProductItemModel, CreateProductItemDto>().ReverseMap();
            CreateMap<UpdateProductItemModel, UpdateProductItemDto>().ReverseMap();
            CreateMap<CreateSpecificationsModel, CreateSpecificationsDto>().ReverseMap();
            CreateMap<UpdateSpecificationsModel, UpdateSpecificationsDto>().ReverseMap();

            // ============================================
            // IDENTITY MAPPINGS
            // ============================================
            CreateMap<RegisterModel, RegisterDto>().ReverseMap();
            CreateMap<LoginModel, LoginUserDto>().ReverseMap();
            CreateMap<GetUserModel, GetUser>().ReverseMap();
            CreateMap<ChangePasswordModel, ChangePasswordDto>().ReverseMap();
            CreateMap<UpdateUserModel, UpdateUserDto>().ReverseMap();
            CreateMap<ProfileSummaryDto, UpdateUserModel>();
            CreateMap<AuthResponseModel, AuthResponse>().ReverseMap();
            CreateMap<BecomeVendorModel, BecomeVendorDto>().ReverseMap();

            CreateMap<ApplicationUser, GenerateTokenRequest>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName ?? src.UserName))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Roles, opt => opt.Ignore());

            CreateMap<ApplicationUser, GetUser>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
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

            CreateMap<VendorProfileDto, VendorHomeModel>();

            // ============================================
            // VENDOR DASHBOARD MAPPINGS
            // ============================================
            CreateMap<VendorProductRowDto, VendorProductRowModel>().ReverseMap();
            CreateMap<VendorProductRankDto, VendorProductRankModel>().ReverseMap();
            CreateMap<VendorProductStatsDto, VendorProductStatsModel>().ReverseMap();
            CreateMap<VendorOrderLineDto, VendorOrderLineModel>().ReverseMap();
            CreateMap<VendorOrderSummaryDto, VendorOrderSummaryModel>().ReverseMap();
            CreateMap<VendorActiveOrderProductDto, VendorActiveOrderProductModel>().ReverseMap();
            CreateMap<VendorOrderStatsDto, VendorOrderStatsModel>().ReverseMap();
            CreateMap<VendorDashboardDataDto, VendorDashboardModel>().ReverseMap();

            // ============================================
            // ORDER MAPPINGS
            // ============================================
            CreateMap<CreateOrderModel, CreateOrderDto>().ReverseMap();
            CreateMap<CreateOrderItemModel, CreateOrderItemDto>().ReverseMap();
            CreateMap<GetOrderModel, GetOrderDto>().ReverseMap();
            CreateMap<GetOrderItemModel, GetOrderItemDto>().ReverseMap();

            // ============================================
            // CART MAPPINGS
            // ============================================
            CreateMap<GetCartDto, GetCartModel>().ReverseMap();
            CreateMap<GetCartItemDto, GetCartItemModel>().ReverseMap();
            CreateMap<CreateCartModel, CreateCartDto>().ReverseMap();
            CreateMap<UpdateCartModel, UpdateCartDto>().ReverseMap();
            CreateMap<CreateCartItemModel, CreateCartItemDto>().ReverseMap();
            CreateMap<UpdateCartItemModel, UpdateCartItemDto>().ReverseMap();
            CreateMap<RemoveCartItemModel, RemoveCartItemRequest>().ReverseMap();
            CreateMap<UpdateCartItemModel, GetCartItemDto>();

            // Entity -> DTO
            CreateMap<eShop.Core.Entities.Carts.Cart, GetCartDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice));

            CreateMap<eShop.Core.Entities.Carts.CartItem, GetCartItemDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CartId, opt => opt.MapFrom(src =>
                    src.Cart != null ? src.Cart.Id : string.Empty))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src =>
                    src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src =>
                    src.Product != null ? src.Product.Name : string.Empty))
                .ForMember(dest => dest.ProductImage, opt => opt.MapFrom(src =>
                    src.Product != null && src.Product.Thumbnail != null
                        ? src.Product.Thumbnail.ResourceURL
                        : string.Empty))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.ProductPrice, opt => opt.MapFrom(src =>
                    src.Product != null ? src.Product.Price : 0))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice));

            // ============================================
            // WISHLIST MAPPINGS
            // ============================================
            CreateMap<CreateWishlistModel, CreateWishlistDto>().ReverseMap();
            CreateMap<UpdateWishlistModel, UpdateWishlistDto>().ReverseMap();
            CreateMap<GetWishlistDto, GetWishlistModel>().ReverseMap();
            CreateMap<GetWishlistProductDto, GetWishlistProductModel>().ReverseMap();
            CreateMap<AddWishlistProductModel, AddWishlistProductRequest>().ReverseMap();
            CreateMap<RemoveWishlistProductModel, AddWishlistProductRequest>().ReverseMap();

            // ============================================
            // REVIEW MAPPINGS
            // ============================================
            CreateMap<CreateReviewModel, CreateReviewDto>().ReverseMap();
            CreateMap<CreateReviewReplyModel, CreateReviewReplyDto>().ReverseMap();
            CreateMap<UpdateReviewModel, UpdateReviewDto>().ReverseMap();
            CreateMap<UpdateReviewReplyModel, UpdateReviewReplyDto>().ReverseMap();
            CreateMap<GetReviewDto, GetReviewModel>().ReverseMap();
            CreateMap<GetReviewReplyDto, GetReviewReplyModel>().ReverseMap();

            // Entity -> DTO
            CreateMap<Review, GetReviewDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src =>
                    src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            CreateMap<ReviewReply, GetReviewReplyDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            // Entity -> Model
            CreateMap<Review, GetReviewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src =>
                    src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.FullName : string.Empty))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => src.Comment))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Replies, opt => opt.MapFrom(src => src.Replies));

            CreateMap<ReviewReply, GetReviewReplyModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.Id : string.Empty))
                .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src =>
                    src.User != null ? src.User.FullName : string.Empty))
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
        }
    }
}