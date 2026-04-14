using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using eShop.Application.Services.Interfaces.Auth;
using eShop.Application.Services.Interfaces.Auth.GenerateToken;
using eShop.Core.Interfaces;
using eShop.Core.Interfaces.IRepos;
using eShop.Infrastructure.Exceptions;
using eShop.Infrastructure.Persistence;
using eShop.Infrastructure.Repositories.Authentication;
using eShop.Infrastructure.Repositories.Common;
using eShop.Infrastructure.Repositories.RepositoyImplement;
using eShop.Infrastructure.Services;
using System.Text;

namespace eShop.Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDBContext>(option
                => option.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOption =>
                    {
                        sqlOption.MigrationsAssembly(typeof(AppDBContext).Assembly.FullName);
                        // ✅ تحسين الأداء: استخدام SplitQuery للـ Multiple Collections
                        sqlOption.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
                    }));

            services.AddScoped(typeof(ICommandRepo<>), typeof(CommandRepo<>));
            services.AddScoped(typeof(IQueryRepo<>), typeof(QueryRepo<>));
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IAuthService, AuthService>();
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            // ✅ إضافة JWT Authentication مع قراءة من الـ Cookie
            var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
            if (jwtSettings != null)
            {
                var key = Encoding.UTF8.GetBytes(jwtSettings.SecretKey!);

                services
                    .AddAuthentication(options =>
                    {
                        // Use Identity's application cookie as the default scheme for MVC
                        options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
                        options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
                        options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
                    })
                    .AddJwtBearer(options =>
                    {
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(key),
                            ValidateIssuer = false,
                            ValidateAudience = false,
                            ValidateLifetime = true,
                            ClockSkew = TimeSpan.Zero
                        };

                        // ✅ اقرأ الـ Token من الـ Cookie إذا لم يكن في الـ Header
                        options.Events = new JwtBearerEvents
                        {
                            OnMessageReceived = context =>
                            {
                                if (context.Request.Cookies.TryGetValue("jwt", out var token))
                                {
                                    context.Token = token;
                                }
                                return Task.CompletedTask;
                            }
                        };
                    });
            }

            return services;
        }

        public static IApplicationBuilder UseGlobalExceptionInfrastructure(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionHandlerMiddleware>();
        }

    }
}