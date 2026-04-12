using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SwiftCart.Application.DependencyInjection;
using SwiftCart.Application.Features.Account.Account;
using SwiftCart.Application.Services.Implementation;
using SwiftCart.Application.Services.Interfaces;
using SwiftCart.Core.Entities.Identity;
using SwiftCart.Infrastructure.DependencyInjection;
using SwiftCart.Infrastructure.Persistence;
using SwiftCart.Infrastructure.Persistence.SeedData;


var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

// inside builder.Services
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(AccountHandler).Assembly));

// Add DependencyInjection Services
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationLayerSerivces();
builder.Services.AddScoped<IProductSearchService, ProductSearchService>();
//builder.Services.AddAutoMapper(map => { }, typeof(SwiftCart.Application.Mapping.MappingProfile).Assembly);
builder.Services.AddAutoMapper(map => { },
    typeof(SwiftCart.Mapping.MappingProfile).Assembly,
    typeof(SwiftCart.Mapping.WebLayerDTOsMappingProfile).Assembly);

// Regist   er seeding service
builder.Services.AddScoped<IDataSeederService, DataSeederService>();

// Add Service Identity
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

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
         .AddCookie(options =>
         {
             options.LoginPath = "/Account/Login";
             options.LogoutPath = "/Account/Logout";
             options.AccessDeniedPath = "/Account/AccessDenied";
             options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
             options.SlidingExpiration = true;
             options.Cookie.HttpOnly = true;
             options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
             options.Cookie.SameSite = SameSiteMode.Strict;
         });


var app = builder.Build();

// User Global Exception Handler Middleware
app.UseGlobalExceptionInfrastructure();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();  // ← مهم جداً! لازم قبل Authorization
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

try
{
    // using (var scope = app.Services.CreateScope())
    // {
    //     var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    //     var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    //     try
    //     {
    //         await AppDBContextSeed.SeedAdminUserAsync(userManager, config);
    //         Console.WriteLine("? Admin user seeded successfully");
    //     }
    //     catch (Exception seedEx)
    //     {
    //         Console.WriteLine($"? Warning: Could not seed admin user: {seedEx.Message}");
    //         // Don't stop the app if seeding fails
    //     }
    // }


    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDBContext>();
        var seederService = scope.ServiceProvider.GetRequiredService<IDataSeederService>();

        await context.Database.MigrateAsync();

        //await FullSeedData.SeedFullDataAsync(context, userManager);
        await seederService.SeedAllDataAsync();
    }   
}
catch (Exception ex)
{
    Console.WriteLine($"Error during startup: {ex.Message}");
}

app.Run();

