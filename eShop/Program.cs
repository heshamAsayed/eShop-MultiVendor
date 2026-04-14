using eShop.Application.DependencyInjection;
using eShop.Application.Features.Account.Account;
using eShop.Core.Entities.Identity;
using eShop.Core.Statics.Payments;
using eShop.Infrastructure.DependencyInjection;
using eShop.Infrastructure.Persistence;
using eShop.Infrastructure.Persistence.SeedData;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
//builder.Services.AddAutoMapper(map => { }, typeof(eShop.Application.Mapping.MappingProfile).Assembly);
builder.Services.AddAutoMapper(map => { },
    typeof(eShop.Application.Mapping.MappingProfile).Assembly,
    typeof(eShop.Mapping.MappingProfile).Assembly
    );

// Regist   er seeding service
//builder.Services.AddScoped<IDataSeederService, DataSeederService>();



//  Payment Configuration
builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("PaymentSettings"));

builder.Services.AddHttpClient();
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
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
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
        //var seederService = scope.ServiceProvider.GetRequiredService<IDataSeederService>();

        await context.Database.MigrateAsync();

        await FullSeedData.SeedFullDataAsync(context, scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>());
        Console.WriteLine("✅ Database migrated successfully");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error during startup: {ex.Message}");
}

app.Run();

