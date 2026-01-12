using CoffeeShop.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CoffeeShop.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedAdminAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

            // Danh sách các role cần có
            var roles = new[] { "Admin", "Cashier", "Viewer", "Barista", "Waiter", "Assistant Manager", "ShopOwner" };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new ApplicationRole
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpper(),
                        Description = $"Default {roleName} role"
                    });
                }
            }

            //  Tạo admin mặc định
            var adminEmail = "admin@coffeeshop.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Default Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // (Tuỳ chọn) Tạo user mẫu cho Seller
            var sellerEmail = "cashier@coffeeshop.com";
            var sellerUser = await userManager.FindByEmailAsync(sellerEmail);

            if (sellerUser == null)
            {
                sellerUser = new ApplicationUser
                {
                    UserName = sellerEmail,
                    Email = sellerEmail,
                    FullName = "Default Cashier",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(sellerUser, "Cashier@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(sellerUser, "Cashier");
                }

            }
        }
    }
}
