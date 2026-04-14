using AutoMapper;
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
using eShop.Core.Entities.Carts;
using eShop.Core.Entities.Categories;
using eShop.Core.Entities.Identity;
using eShop.Core.Entities.Orders;
using eShop.Core.Entities.Products;
using eShop.Core.Entities.Products.Comments;
using eShop.Core.Entities.SubscribeOffers;
using eShop.Core.Entities.WishList;

namespace eShop.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ============================================
            // PRODUCTS MAPPINGS
            // ============================================
            CreateMap<Product, GetProduct>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Category != null ? src.Category.Id : string.Empty))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.SellerName, opt => opt.MapFrom(src => src.Vendor != null
                    ? (!string.IsNullOrEmpty(src.Vendor.StoreName)
                        ? src.Vendor.StoreName
                        : (src.Vendor.User != null ? src.Vendor.User.UserName ?? string.Empty : string.Empty))
                    : string.Empty))
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.MapFrom(src => src.Thumbnail != null ? src.Thumbnail.ResourceURL : string.Empty))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Reviews != null && src.Reviews.Any()
                    ? src.Reviews.Average(r => (double)r.Rating)
                    : 0d))
                .ForMember(dest => dest.ProductItems, opt => opt.MapFrom(src => src.ProductItems != null ? src.ProductItems.ToList() : new List<ProductItem>()));

            CreateMap<GetProduct, Product>()
                .ForMember(dest => dest.ProductItems, opt => opt.Ignore())
                .ForMember(dest => dest.Reviews, opt => opt.Ignore())
                .ForMember(dest => dest.Thumbnail, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Vendor, opt => opt.Ignore());
            CreateMap<UpdateProduct, Product>().ReverseMap();
            CreateMap<CreateProduct, Product>()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Thumbnail, opt => opt.Ignore())
                .ForMember(dest => dest.Vendor, opt => opt.Ignore())
                .ForMember(dest => dest.Items, opt => opt.Ignore())
                .ForMember(dest => dest.ProductItems, opt => opt.Ignore())
                .ForMember(dest => dest.Reviews, opt => opt.Ignore())
                .ConstructUsing(src => new Product(src.Name, src.Description, src.Price, src.Stock, null!, null!));

            // ============================================
            // PRODUCT ITEMS MAPPINGS
            // ============================================
            CreateMap<CreateProductItemDto, ProductItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Specifications, opt => opt.Ignore());

            CreateMap<ProductItem, GetProductItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product != null ? src.Product.Id : string.Empty))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images != null
                    ? src.Images.Where(i => i.IsImage).Select(i => i.ResourceURL).ToList()
                    : new List<string>()))
                .ForMember(dest => dest.VideoUrl, opt => opt.MapFrom(src => src.Images != null && src.Images.Any(i => !i.IsImage)
                    ? src.Images.First(i => !i.IsImage).ResourceURL
                    : null))
                .ForMember(dest => dest.Specifications, opt => opt.MapFrom(src => src.Specifications));

            CreateMap<GetProductItemDto, ProductItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Images, opt => opt.Ignore())
                .ForMember(dest => dest.Specifications, opt => opt.Ignore());

            CreateMap<UpdateProductItemDto, ProductItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Specifications, opt => opt.Ignore());

            CreateMap<Product, VendorProductRowDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.ReturnsCount, opt => opt.MapFrom(src => src.Retireved))
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.MapFrom(src => src.Thumbnail != null ? src.Thumbnail.ResourceURL : string.Empty));
            // ============================================
            // SPECIFICATIONS MAPPINGS
            // ============================================
            CreateMap<CreateSpecificationsDto, Specifications>().ReverseMap();
            CreateMap<Specifications, GetSpecificationsDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SpecKey, opt => opt.MapFrom(src => src.SpecKey))
                .ForMember(dest => dest.SpecValue, opt => opt.MapFrom(src => src.SpecValue));

            CreateMap<GetSpecificationsDto, Specifications>()
                .ForMember(dest => dest.ProductItem, opt => opt.Ignore());

            CreateMap<UpdateSpecificationsDto, Specifications>();

            // ============================================
            // REVIEWS MAPPINGS
            // ============================================
            CreateMap<CreateReviewDto, Review>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());

            CreateMap<GetReviewDto, Review>().ReverseMap()
                .ForMember(dest => dest.UserFullName,
                    opt => opt.MapFrom(src => src.User.FullName));

            CreateMap<UpdateReviewDto, Review>();

            // ============================================ 
            // CATEGORIES MAPPINGS
            // ============================================
            CreateMap<GetCategory, Category>().ReverseMap();
            CreateMap<UpdateCategory, Category>().ReverseMap();
            CreateMap<CreateCategory, Category>().ReverseMap();

            // ============================================
            // USERS MAPPINGS
            // ============================================
            CreateMap<ApplicationUser, GetUser>()
                .ForMember(dest => dest.Cart,
                    opt => opt.MapFrom(src => src.Cart))
                .ForMember(dest => dest.Wishlist,
                    opt => opt.MapFrom(src => src.Wishlist))
                .ForMember(dest => dest.Orders,
                    opt => opt.MapFrom(src => src.Orders))
                .ForMember(dest => dest.VendorProfile,
                    opt => opt.MapFrom(src => src.VendorProfile));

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

            // ✅ NEW: BecomeVendorDto → VendorProfile mapping
            CreateMap<BecomeVendorDto, VendorProfile>()
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.Ignore())
                .ForMember(dest => dest.IsRejected, opt => opt.Ignore())
                .ForMember(dest => dest.JoinedAt, opt => opt.Ignore());

            CreateMap<RegisterDto, ApplicationUser>()
                .ConstructUsing(src => new ApplicationUser(src.Email, src.FullName))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.PhoneNumber));

            CreateMap<UpdateUserDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<GenerateTokenRequest, ApplicationUser>().ReverseMap();
            // ============================================
            // CART MAPPINGS
            // ============================================
            CreateMap<CreateCartDto, Cart>();

            CreateMap<Cart, GetCartDto>()
                .ForMember(dest => dest.Items,
                    opt => opt.MapFrom(src => src.CartItems))
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.MapFrom(src => src.TotalPrice))
                .ReverseMap();

            CreateMap<UpdateCartDto, Cart>();

            // ============================================
            // CART ITEM MAPPINGS
            // ============================================
            CreateMap<CreateCartItemDto, CartItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Cart, opt => opt.Ignore());

            CreateMap<CartItem, GetCartItemDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.ProductPrice,
                    opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.ProductImage,
                    opt => opt.MapFrom(src => src.Product != null && src.Product.Thumbnail != null ? src.Product.Thumbnail.ResourceURL : string.Empty))
                .ForMember(dest => dest.ProductId,
                    opt => opt.MapFrom(src => src.Product.Id))
                .ForMember(dest => dest.CartId,
                    opt => opt.MapFrom(src => src.Cart.Id))
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.MapFrom(src => src.TotalPrice))
                .ReverseMap();

            CreateMap<UpdateCartItemDto, CartItem>();

            // ============================================
            // ORDER MAPPINGS
            // ============================================
            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.User, opt => opt.Ignore());
            //.ForMember(dest => dest.OrderNumber, opt => opt.Ignore());

            CreateMap<Order, GetOrderDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.orderItems))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount));

            CreateMap<GetOrderDto, Order>()
                .ForMember(dest => dest.orderItems, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());

            CreateMap<UpdateOrderDto, Order>();

            // ============================================
            // ORDER ITEM MAPPINGS
            // ============================================
            CreateMap<CreateOrderItemDto, OrderItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Order, opt => opt.Ignore());

            CreateMap<OrderItem, GetOrderItemDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : string.Empty))
                .ForMember(dest => dest.PriceAtPurchase, opt => opt.MapFrom(src => src.PriceItem))
                .ForMember(dest => dest.TotalPrice, opt => opt.MapFrom(src => src.TotalPrice));

            CreateMap<GetOrderItemDto, OrderItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Order, opt => opt.Ignore())
                .ForMember(dest => dest.PriceItem, opt => opt.MapFrom(src => src.PriceAtPurchase));

            // ============================================
            // VENDOR DASHBOARD (Entity → DTO)
            // ============================================
            CreateMap<Product, VendorProductRowDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.ReturnsCount, opt => opt.MapFrom(src => src.Retireved))
                .ForMember(dest => dest.ThumbnailUrl,
                    opt => opt.MapFrom(src => src.Thumbnail != null ? src.Thumbnail.ResourceURL : null));

            CreateMap<Order, VendorOrderSummaryDto>()
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.VendorLines, opt => opt.Ignore());

            CreateMap<OrderItem, VendorOrderLineDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : string.Empty));

            // ============================================
            // OFFER MAPPINGS
            // ============================================
            CreateMap<CreateOfferDto, Offer>()
                .ForMember(dest => dest.Product, opt => opt.Ignore());

            CreateMap<GetOfferDto, Offer>().ReverseMap();

            CreateMap<UpdateOfferDto, Offer>();

            // ============================================
            // SUBSCRIBE MAPPINGS
            // ============================================
            CreateMap<CreateSubscribeDto, Subscribe>()
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore());

            CreateMap<GetSubscribeDto, Subscribe>().ReverseMap();

            CreateMap<UpdateSubscribeDto, Subscribe>();

            // ============================================
            // WISHLIST MAPPINGS
            // ============================================
            CreateMap<CreateWishlistDto, Wishlist>()
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Products, opt => opt.Ignore());

            CreateMap<GetWishlistDto, Wishlist>().ReverseMap()
                .ForMember(dest => dest.Products,
                    opt => opt.MapFrom(src => src.Products.Select(p => new GetWishlistProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        Stock = p.Stock
                    }).ToList()));

            CreateMap<UpdateWishlistDto, Wishlist>();

            CreateMap<GetWishlistProductDto, Product>().ReverseMap();
        }
    }
}
