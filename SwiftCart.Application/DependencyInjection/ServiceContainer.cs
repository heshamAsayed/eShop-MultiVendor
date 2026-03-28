using Microsoft.Extensions.DependencyInjection;
using SwiftCart.Application.Services.Implementation;
using SwiftCart.Application.Services.Interfaces;

namespace SwiftCart.Application.DependencyInjection
{
    public static class ServiceConainer
    {
        public static IServiceCollection AddApplicationLayerSerivces(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategorySerivce>();




            return services;
        }
    }
}
