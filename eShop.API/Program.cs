using eShop.Application.DependencyInjection;
using eShop.Application.Features.Account.Account;
using eShop.Application.Services.Interfaces.Auth.GenerateToken;
using eShop.Core.Entities.Identity;
using eShop.Core.Statics.Payments;
using eShop.Infrastructure.DependencyInjection;
using eShop.Infrastructure.Persistence;
using eShop.Infrastructure.Persistence.SeedData;
using eShop.Infrastructure.Repositories.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ==============================
// 1. Add Services
// ==============================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ==============================
// 2. Optimized Swagger Configuration
// ==============================
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "eShop API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token: Bearer {your_token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ==============================
// 3. Application Services
// ==============================
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AccountHandler).Assembly));
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationLayerSerivces();
builder.Services.AddAutoMapper(map => { },
    typeof(eShop.Application.Mapping.MappingProfile).Assembly);

// JWT Settings & Provider
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<IJwtProvider, JwtProvider>();

// ==============================
// 4. Authentication & Identity
// ==============================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<AppDBContext>()
.AddDefaultTokenProviders();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

// ==============================
// 5. Payment Configuration
// ==============================
builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("PaymentSettings"));

// ==============================
// 6. HTTP Client
// ==============================
builder.Services.AddHttpClient();

var app = builder.Build();

// ==============================
// 7. Middleware Pipeline
// ==============================
app.UseGlobalExceptionInfrastructure();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "eShop API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ==============================
// 8. Seed Data
// ==============================
try
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDBContext>();

        await context.Database.MigrateAsync();
        await FullSeedData.SeedFullDataAsync(context, scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>());
        Console.WriteLine("✅ Database migrated successfully");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error during migration: {ex.Message}");
}

app.Run();
