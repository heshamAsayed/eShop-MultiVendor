using Microsoft.Extensions.DependencyInjection;
using SwiftCart.Application.Services.Implementation;
using SwiftCart.Application.Services.Implementation.Auth;
using SwiftCart.Application.Services.Implementation.CartServices;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.CartServices;

namespace SwiftCart.Application.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddApplicationLayerSerivces(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategorySerivce>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IWishlistService, WishlistService>();

            return services;
        }

    }
}
