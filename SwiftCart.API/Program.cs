using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SwiftCart.Application.DependencyInjection;
using SwiftCart.Application.Features.Account.Account;
using SwiftCart.Application.Services.Interfaces.Auth.GenerateToken;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Infrastructure.DependencyInjection;
using SwiftCart.Infrastructure.Persistence;
using SwiftCart.Infrastructure.Persistence.SeedData;
using SwiftCart.Infrastructure.Repositories.Authentication;
using System.Text;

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
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SwiftCart API", Version = "v1" });

    // إضافة تعريف الأمان (المكان اللي هتدخل فيه التوكن)
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token: Bearer {your_token}"
    });

    // الربط بين التعريف والعمليات (عشان يظهر القفل 🔒)
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer" // لازم يطابق الاسم اللي فوق في AddSecurityDefinition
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
builder.Services.AddAutoMapper(map => { }, typeof(SwiftCart.Application.Mapping.MappingProfile).Assembly);

// JWT Settings & Provider
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddScoped<IJwtProvider, JwtProvider>();

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();

// ==============================
// 4. Authentication & Identity
// ==============================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ClockSkew = TimeSpan.Zero
    };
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

var app = builder.Build();

// ==============================
// 5. Middleware Pipeline
// ==============================
app.UseGlobalExceptionInfrastructure();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SwiftCart API V1");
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
// 6. Seed Data
// ==============================
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    try
    {
        await AppDBContextSeed.SeedAdminUserAsync(userManager, config);
        Console.WriteLine("✅ Admin user seeded successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error during seeding: {ex.Message}");
    }
}

app.Run();