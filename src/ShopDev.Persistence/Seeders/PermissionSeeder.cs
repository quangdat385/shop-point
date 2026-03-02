using ShopDev.Domain.Entities;
using ShopDev.Application.Shared;

namespace ShopDev.Persistence.Seeders
{
    public static class PermissionSeeder
    {
        public static async Task SeedPermissionsAsync(AppDbContext context)
        {
            if (context.Permissions.Any())
                return; // Đã có data

            var permissions = new List<Permission>
            {
   // ==================== USER MANAGEMENT ====================
            new Permission { PermissionCode = AppPermissions.ViewAllUsers,  PermissionName = "View All Users",       Category = "Users", Description = "View all users in the system",  IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewUser,        PermissionName = "View User",            Category = "Users", Description = "View specific user details",   IsActive = true },
            new Permission { PermissionCode = AppPermissions.CreateUser,      PermissionName = "Create User", Category = "Users", Description = "Create new users",       IsActive = true },
            new Permission { PermissionCode = AppPermissions.UpdateUser,      PermissionName = "Update User",          Category = "Users", Description = "Update user information",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.DeleteUser,      PermissionName = "Delete User",          Category = "Users", Description = "Delete users from the system",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.ManageUserRoles, PermissionName = "Manage User Roles",    Category = "Users", Description = "Assign and manage user roles",             IsActive = true },

       // ==================== SHOP MANAGEMENT ====================
            new Permission { PermissionCode = AppPermissions.ViewAllShops,    PermissionName = "View All Shops",       Category = "Shops", Description = "View all shops in the platform",        IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewOwnShop,     PermissionName = "View Own Shop",        Category = "Shops", Description = "View own shop details",    IsActive = true },
            new Permission { PermissionCode = AppPermissions.CreateShop,      PermissionName = "Create Shop",      Category = "Shops", Description = "Create new shop",         IsActive = true },
            new Permission { PermissionCode = AppPermissions.UpdateShop,      PermissionName = "Update Shop",          Category = "Shops", Description = "Update shop information",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.DeleteShop,      PermissionName = "Delete Shop",   Category = "Shops", Description = "Delete shop from platform",           IsActive = true },
            new Permission { PermissionCode = AppPermissions.ApproveShop,     PermissionName = "Approve Shop",     Category = "Shops", Description = "Approve new shop registration",             IsActive = true },
            new Permission { PermissionCode = AppPermissions.SuspendShop,     PermissionName = "Suspend Shop",   Category = "Shops", Description = "Suspend shop operations",           IsActive = true },

      // ==================== PRODUCT MANAGEMENT ====================
            new Permission { PermissionCode = AppPermissions.ViewAllProducts,    PermissionName = "View All Products",    Category = "Products", Description = "View all products in the platform",        IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewOwnProducts,    PermissionName = "View Own Products",    Category = "Products", Description = "View own shop products",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewPublicProducts, PermissionName = "View Public Products", Category = "Products", Description = "View public product listings",           IsActive = true },
            new Permission { PermissionCode = AppPermissions.CreateProduct,      PermissionName = "Create Product",       Category = "Products", Description = "Create new products",      IsActive = true },
            new Permission { PermissionCode = AppPermissions.UpdateProduct,      PermissionName = "Update Product",       Category = "Products", Description = "Update product information",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.DeleteProduct,      PermissionName = "Delete Product",       Category = "Products", Description = "Delete products",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.ManageProductMedia, PermissionName = "Manage Product Media",     Category = "Products", Description = "Manage product images and videos",         IsActive = true },

      // ==================== INVENTORY MANAGEMENT ====================
            new Permission { PermissionCode = AppPermissions.ViewAllInventory,   PermissionName = "View All Inventory",       Category = "Inventory", Description = "View inventory across all shops",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewOwnInventory,   PermissionName = "View Own Inventory",     Category = "Inventory", Description = "View own shop inventory",       IsActive = true },
            new Permission { PermissionCode = AppPermissions.UpdateInventory,    PermissionName = "Update Inventory",         Category = "Inventory", Description = "Update inventory stock levels", IsActive = true },
            new Permission { PermissionCode = AppPermissions.AdjustStock,        PermissionName = "Adjust Stock", Category = "Inventory", Description = "Adjust stock quantities (add/remove)",     IsActive = true },
            new Permission { PermissionCode = AppPermissions.TransferStock, PermissionName = "Transfer Stock",        Category = "Inventory", Description = "Transfer stock between warehouses",     IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewStockHistory,   PermissionName = "View Stock History",Category = "Inventory", Description = "View stock movement history",   IsActive = true },
            new Permission { PermissionCode = AppPermissions.ManageWarehouses,   PermissionName = "Manage Warehouses",        Category = "Inventory", Description = "Manage warehouse locations",         IsActive = true },

     // ==================== ORDER MANAGEMENT ====================
            new Permission { PermissionCode = AppPermissions.ViewAllOrders,      PermissionName = "View All Orders",       Category = "Orders",    Description = "View all orders in the platform",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewShopOrders,  PermissionName = "View Shop Orders",     Category = "Orders",    Description = "View orders for own shop",         IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewOwnOrders,      PermissionName = "View Own Orders",          Category = "Orders",    Description = "View own purchase orders",      IsActive = true },
            new Permission { PermissionCode = AppPermissions.CreateOrder, PermissionName = "Create Order",     Category = "Orders",    Description = "Create new orders",      IsActive = true },
            new Permission { PermissionCode = AppPermissions.ProcessOrder,       PermissionName = "Process Order",          Category = "Orders",    Description = "Process and update order status",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.CancelOrder,        PermissionName = "Cancel Order",         Category = "Orders",    Description = "Cancel orders",     IsActive = true },
            new Permission { PermissionCode = AppPermissions.RefundOrder,        PermissionName = "Refund Order",    Category = "Orders",    Description = "Process order refunds",      IsActive = true },

   // ==================== DISCOUNT MANAGEMENT ====================
            new Permission { PermissionCode = AppPermissions.CreatePlatformDiscount, PermissionName = "Create Platform Discount", Category = "Discounts", Description = "Create platform-wide discounts",  IsActive = true },
            new Permission { PermissionCode = AppPermissions.CreateShopDiscount,     PermissionName = "Create Shop Discount",     Category = "Discounts", Description = "Create shop-specific discounts",       IsActive = true },
            new Permission { PermissionCode = AppPermissions.UpdateDiscount,         PermissionName = "Update Discount",          Category = "Discounts", Description = "Update discount information",       IsActive = true },
            new Permission { PermissionCode = AppPermissions.DeleteDiscount,       PermissionName = "Delete Discount",          Category = "Discounts", Description = "Delete discounts",   IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewDiscounts,          PermissionName = "View Discounts",  Category = "Discounts", Description = "View available discounts", IsActive = true },

                // ==================== CATEGORY & LOCATION ====================
            new Permission { PermissionCode = AppPermissions.ManageCategories,   PermissionName = "Manage Categories",     Category = "Categories", Description = "Create, update, delete categories",       IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewCategories,  PermissionName = "View Categories",          Category = "Categories", Description = "View product categories",       IsActive = true },
            new Permission { PermissionCode = AppPermissions.ManageLocations,    PermissionName = "Manage Locations",         Category = "Locations",  Description = "Create, update, delete locations",        IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewLocations,      PermissionName = "View Locations",           Category = "Locations",  Description = "View available locations",                IsActive = true },

             // ==================== REPORTS & ANALYTICS ====================
              new Permission { PermissionCode = AppPermissions.ViewPlatformReports, PermissionName = "View Platform Reports",   Category = "Reports",   Description = "View platform-wide reports and analytics", IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewShopReports,     PermissionName = "View Shop Reports",       Category = "Reports",   Description = "View shop-specific reports",        IsActive = true },
              new Permission { PermissionCode = AppPermissions.ViewSalesReports,    PermissionName = "View Sales Reports",      Category = "Reports",   Description = "View sales reports and statistics",   IsActive = true },
            new Permission { PermissionCode = AppPermissions.ExportReports,       PermissionName = "Export Reports",     Category = "Reports",   Description = "Export reports to various formats",        IsActive = true },

         // ==================== COMMUNICATION ====================
            new Permission { PermissionCode = AppPermissions.ModerateMessages,   PermissionName = "Moderate Messages",        Category = "Messages",  Description = "Moderate user messages and communications", IsActive = true },
            new Permission { PermissionCode = AppPermissions.ManageMessages,     PermissionName = "Manage Messages",  Category = "Messages",  Description = "Manage shop messages and customer support", IsActive = true },
            new Permission { PermissionCode = AppPermissions.SendMessages,       PermissionName = "Send Messages",            Category = "Messages",  Description = "Send messages to shops or support",    IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewMessages,   PermissionName = "View Messages",            Category = "Messages",  Description = "View messages and conversations",           IsActive = true },

          // ==================== SYSTEM ====================
            new Permission { PermissionCode = AppPermissions.ManageSystemSettings, PermissionName = "Manage System Settings", Category = "System",    Description = "Manage platform system settings",          IsActive = true },
            new Permission { PermissionCode = AppPermissions.ViewAuditLogs,     PermissionName = "View Audit Logs",    Category = "System",    Description = "View system audit logs and activity",      IsActive = true },
            new Permission { PermissionCode = AppPermissions.ManageDatabase,    PermissionName = "Manage Database",        Category = "System",    Description = "Access database management tools",         IsActive = true },
            new Permission { PermissionCode = AppPermissions.EmergencyControls,    PermissionName = "Emergency Controls",     Category = "System",    Description = "Access emergency system controls",   IsActive = true }
      };

            await context.Permissions.AddRangeAsync(permissions);
            await context.SaveChangesAsync();
        }
    }
}
