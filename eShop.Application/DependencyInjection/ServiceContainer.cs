using Microsoft.Extensions.DependencyInjection;
using eShop.Application.Services.Implementation;
using eShop.Application.Services.Implementation.Auth;
using eShop.Application.Services.Implementation.CartServices;
using eShop.Application.Services.Implementation.Offers;
using eShop.Application.Services.Implementation.Orders;
using eShop.Application.Services.Implementation.Products;
using eShop.Application.Services.Implementation.Reviews;
using eShop.Application.Services.Implementation.Subscribes;
using eShop.Application.Services.Implementation.Vendors;
using eShop.Application.Services.Interfaces;
using eShop.Application.Services.Interfaces.Auth;
using eShop.Application.Services.Interfaces.CartServices;
using eShop.Application.Services.Interfaces.Offers;
using eShop.Application.Services.Interfaces.Orders;
using eShop.Application.Services.Interfaces.Products;
using eShop.Application.Services.Interfaces.Reviews;
using eShop.Application.Services.Interfaces.Subscribes;
using eShop.Application.Services.Interfaces.Vendors;

namespace eShop.Application.DependencyInjection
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
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IProductSearchService, ProductSearchService>();
            services.AddHttpClient();

            return services;
        }
    }
}
