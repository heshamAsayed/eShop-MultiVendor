using Microsoft.Extensions.DependencyInjection;
using SwiftCart.Application.Services.Implementation;
using SwiftCart.Application.Services.Implementation.Auth;
using SwiftCart.Application.Services.Implementation.CartServices;
using SwiftCart.Application.Services.Implementation.Offers;
using SwiftCart.Application.Services.Implementation.Orders;
using SwiftCart.Application.Services.Implementation.Products;
using SwiftCart.Application.Services.Implementation.Reviews;
using SwiftCart.Application.Services.Implementation.Subscribes;
using SwiftCart.Application.Services.Implementation.Vendors;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;
using SwiftCart.Application.Services.Interfaces.Offers;
using SwiftCart.Application.Services.Interfaces.Orders;
using SwiftCart.Application.Services.Interfaces.Products;
using SwiftCart.Application.Services.Interfaces.Reviews;
using SwiftCart.Application.Services.Interfaces.Subscribes;
using SwiftCart.Application.Services.Interfaces.Vendors;

namespace SwiftCart.Application.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddApplicationLayerSerivces(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategorySerivce>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IWishlistService, WishlistService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IOfferService, OfferService>();
            services.AddScoped<ISubscribeService, SubscribeService>();
            services.AddScoped<IVendorProfileService, VendorProfileService>();
            services.AddScoped<IProductItemService, ProductItemService>();
            services.AddScoped<ISpecificationsService, SpecificationsService>();

            return services;
        }
    }
}
