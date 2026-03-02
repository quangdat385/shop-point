using ShopDev.Domain.Entities;
using ShopDev.Application.Shared;

namespace ShopDev.Persistence.Seeders
{
    public static class UserRoleSeeder
    {
        public static async Task SeedUserRolesAsync(AppDbContext context)
        {
            if (context.UserRoles.Any())
                return; // Đã có data

            var roles = new List<UserRole>
            {
         // ==================== PLATFORM ROLES ====================
                new UserRole
                {
                    RoleName = AppRoles.SystemAdmin,
                    RoleDescription = "Super Administrator with full system access and emergency controls. Can manage everything including other admins.",
                    UserCreated = 1 // System user
                },
                new UserRole
                {
                    RoleName = AppRoles.Admin,
                    RoleDescription = "Platform Administrator who manages the marketplace, approves shops, and handles platform-wide operations.",
                    UserCreated = 1
                },

           // ==================== SHOP ROLES ====================
                new UserRole
                {
                    RoleName = AppRoles.ShopOwner,
                    RoleDescription = "Shop Owner who has full control over their shop, products, staff, and financial reports.",
                    UserCreated = 1
                },
                new UserRole
                {
                    RoleName = AppRoles.ShopManager,
                    RoleDescription = "Shop Manager who manages daily operations, products, inventory, and staff under shop owner supervision.",
                    UserCreated = 1
                },
                new UserRole
                {
                    RoleName = AppRoles.Seller,
                    RoleDescription = "Sales Staff who processes orders, updates order status, and provides customer support.",
                    UserCreated = 1
                },

             // ==================== CUSTOMER ROLES ====================
                new UserRole
                {
                   RoleName = AppRoles.Customer,
                    RoleDescription = "Registered customer who can browse products, place orders, and manage their account.",
                    UserCreated = 1
                },
                new UserRole
                {
                    RoleName = AppRoles.Guest,
                    RoleDescription = "Anonymous visitor with limited access to public content only.",
                    UserCreated = 1
                }
            };

            await context.UserRoles.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }
    }
}
