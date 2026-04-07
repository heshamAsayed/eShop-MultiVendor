using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SwiftCart.Application.Services.Interfaces.Auth;
using SwiftCart.Application.Services.Interfaces.Auth.GenerateToken;
using SwiftCart.Core.Interfaces;
using SwiftCart.Core.Interfaces.IRepos;
using SwiftCart.Infrastructure.Exceptions;
using SwiftCart.Infrastructure.Persistence;
using SwiftCart.Infrastructure.Repositories.Authentication;
using SwiftCart.Infrastructure.Repositories.Common;
using SwiftCart.Infrastructure.Repositories.RepositoyImplement;
using SwiftCart.Infrastructure.Services;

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
            services.AddScoped(typeof(ICommandRepo<>), typeof(CommandRepo<>));
            services.AddScoped(typeof(IQueryRepo<>), typeof(QueryRepo<>));
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IAuthService, AuthService>();
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));



            return services;
        }

        public static IApplicationBuilder UseGlobalExceptionInfrastructure(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlerMiddleware>();
        }

    }
}