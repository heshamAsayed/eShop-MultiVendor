using AutoMapper;
using SwiftCart.Application.DTOs.Carts;
using SwiftCart.Application.DTOs.Category;
using SwiftCart.Application.DTOs.Identity;
using SwiftCart.Application.DTOs.Identity.Users;
using SwiftCart.Application.DTOs.Identity.Vendor;
using SwiftCart.Application.DTOs.Offers;
using SwiftCart.Application.DTOs.Orders;
using SwiftCart.Application.DTOs.Product;
using SwiftCart.Application.DTOs.Subscribes;
using SwiftCart.Application.DTOs.WishLists;
using SwiftCart.Core.Entities.Carts;
using SwiftCart.Core.Entities.Categories;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Core.Entities.Orders;
using SwiftCart.Core.Entities.Products;
using SwiftCart.Core.Entities.SubscribeOffers;
using SwiftCart.Core.Entities.WishList;

namespace SwiftCart.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ============================================
            // PRODUCTS MAPPINGS
            // ============================================
            CreateMap<GetProduct, Product>().ReverseMap();
            CreateMap<UpdateProduct, Product>().ReverseMap();
            CreateMap<CreateProduct, Product>()
             .ForMember(dest => dest.Category, opt => opt.Ignore())
             .ConstructUsing(src => new Product(src.Name, src.Description, src.Price, src.Stock, null!, null!));

            // ============================================
            // PRODUCT ITEMS MAPPINGS
            // ============================================
            CreateMap<CreateProductItemDto, ProductItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Specifications, opt => opt.Ignore());

            CreateMap<GetProductItemDto, ProductItem>().ReverseMap();

            CreateMap<UpdateProductItemDto, ProductItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Specifications, opt => opt.Ignore());

            // ============================================
            // SPECIFICATIONS MAPPINGS
            // ============================================
            CreateMap<CreateSpecificationsDto, Specifications>().ReverseMap();
            CreateMap<GetSpecificationsDto, Specifications>().ReverseMap();
            CreateMap<UpdateSpecificationsDto, Specifications>();

            // ============================================
            // REVIEWS MAPPINGS
            // ============================================
            CreateMap<CreateReviewDto, Review>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.ParentReview, opt => opt.Ignore());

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
            CreateMap<GetUser, ApplicationUser>().ReverseMap()
                .ForMember(dest => dest.CartId,
                    opt => opt.MapFrom(src => src.Cart != null ? src.Cart.Id : string.Empty))
                .ForMember(dest => dest.WishlistId,
                    opt => opt.MapFrom(src => src.Wishlist != null ? src.Wishlist.Id : string.Empty))
                .ForMember(dest => dest.IsVendor,
                    opt => opt.MapFrom(src => src.VendorProfile != null))
                .ForMember(dest => dest.VendorStoreName,
                    opt => opt.MapFrom(src => src.VendorProfile != null ? src.VendorProfile.StoreName : null));
            CreateMap<VendorProfileDto, VendorProfile>().ReverseMap();
            CreateMap<RegisterDto, ApplicationUser>()
                .ConstructUsing(src => new ApplicationUser(src.Email, src.FullName))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.PhoneNumber));
            CreateMap<UpdateUserDto, ApplicationUser>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            CreateMap<UpdateUserDto, ApplicationUser>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ============================================
            // CART MAPPINGS
            // ============================================
            CreateMap<CreateCartDto, Cart>();
            CreateMap<GetCartDto, Cart>().ReverseMap();
            CreateMap<UpdateCartDto, Cart>();

            // ============================================
            // CART ITEM MAPPINGS
            // ============================================
            CreateMap<CreateCartItemDto, CartItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Cart, opt => opt.Ignore());

            CreateMap<GetCartItemDto, CartItem>().ReverseMap()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.ProductImage,
                    opt => opt.MapFrom(src => src.Product.ThumbnailUrl))
                .ForMember(dest => dest.ProductPrice,
                    opt => opt.MapFrom(src => src.Product.Price));

            CreateMap<UpdateCartItemDto, CartItem>();

            // ============================================
            // ORDER MAPPINGS
            // ============================================
            CreateMap<CreateOrderDto, Order>()
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.Items, opt => opt.Ignore());

            CreateMap<GetOrderDto, Order>().ReverseMap();

            CreateMap<UpdateOrderDto, Order>();

            // ============================================
            // ORDER ITEM MAPPINGS
            // ============================================
            CreateMap<CreateOrderItemDto, OrderItem>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.Order, opt => opt.Ignore());

            CreateMap<GetOrderItemDto, OrderItem>().ReverseMap()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name));

            // ============================================
            // OFFER MAPPINGS
            // ============================================
            CreateMap<CreateOfferDto, Offer>()
                .ForMember(dest => dest.Product, opt => opt.Ignore());

            CreateMap<GetOfferDto, Offer>().ReverseMap()
                .ForMember(dest => dest.IsActive,
                    opt => opt.MapFrom(src => src.IsActive));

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
                        ThumbnailUrl = p.ThumbnailUrl,
                        Stock = p.Stock
                    }).ToList()));

            CreateMap<UpdateWishlistDto, Wishlist>();

            CreateMap<GetWishlistProductDto, Product>().ReverseMap();
        }
    }
}
