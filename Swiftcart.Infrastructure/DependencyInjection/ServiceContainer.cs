using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SwiftCart.Core.Interfaces;
using SwiftCart.Infrastructure.Persistence;
using SwiftCart.Infrastructure.Repositories.Common;

namespace SwiftCart.Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDBContext>(option
                => option.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                sqlOption =>
                {
                    //sqlOption.EnableRetryOnFailure();
                    sqlOption.MigrationsAssembly(typeof(AppDBContext).Assembly.FullName);
                }));
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();



            return services;
        }


    }
}
