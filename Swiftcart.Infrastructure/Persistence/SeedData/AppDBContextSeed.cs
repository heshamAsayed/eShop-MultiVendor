using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SwiftCart.Core.Entities.Identity;

namespace SwiftCart.Infrastructure.Persistence.SeedData
{
    public static class AppDBContextSeed
    {
        private static string AdminRole = "Admin-Role-Id";
        private static string AdminUserId = "Admin-User-Id";
        private static string UserRole = "User-Role-Id";
        private static string VenderRole = "Vender-Role-Id";
        private static string adminEmail;
        private static string adminFullName;
        private static string adminPassword;

        public static void SeedRoles(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IdentityRole>().HasData(
              new IdentityRole { Id = AdminRole, Name = "Admin", NormalizedName = "ADMIN" },
              new IdentityRole { Id = UserRole, Name = "User", NormalizedName = "USER" },
              new IdentityRole { Id = VenderRole, Name = "Vender", NormalizedName = "VENDER" }
          );

        }


        // Not Working حاليا Im
        private static void SeedData(this ModelBuilder modelBuilder, IConfiguration config)
        {

            GetAdminData(config);
            var AdminUser = new ApplicationUser(adminEmail, adminFullName)
            {
                Id = AdminUserId,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };
            var PasswordHash = new PasswordHasher<ApplicationUser>();
            AdminUser.PasswordHash = PasswordHash.HashPassword(AdminUser, adminPassword);

            modelBuilder.Entity<ApplicationUser>().HasData(AdminUser);
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string> { RoleId = AdminRole, UserId = AdminUserId }
            );

        }



        private static void GetAdminData(IConfiguration config)
        {
            adminEmail = config["InitialAdmin:Email"] ?? "admin@admin.com";
            adminFullName = config["InitialAdmin:FullName"] ?? "Admin User";
            adminPassword = config["InitialAdmin:Password"] ?? "Admin@123";

        }




        public static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, IConfiguration config)
        {
            GetAdminData(config);
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser(adminEmail, adminFullName)
                {
                    Id = AdminUserId,
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                await userManager.CreateAsync(adminUser, adminPassword);
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}