using Microsoft.Extensions.DependencyInjection;
using SwiftCart.Core.Interfaces;
using SwiftCart.Infrastructure.Repositories.Common;

namespace SwiftCart.Infrastructure.DependencyInjection
{
    public static class ServiceConainer
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(IGenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();



            return services;
        }


    }
}
