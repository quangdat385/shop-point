namespace ShopDev.Application.Shared
{
    public static class AppRolePermissions
    {
        public static readonly Dictionary<string, List<string>> RolePermissionMap = new()
        {
          // ==================== SYSTEM ADMIN - FULL ACCESS ====================
            {
                AppRoles.SystemAdmin, new List<string>
                {
                // User Management - Full
                    AppPermissions.ViewAllUsers,
                    AppPermissions.ViewUser,
                    AppPermissions.CreateUser,
                    AppPermissions.UpdateUser,
                    AppPermissions.DeleteUser,
                    AppPermissions.ManageUserRoles,
        
                  // Shop Management - Full
                    AppPermissions.ViewAllShops,
                    AppPermissions.ViewOwnShop,
                    AppPermissions.CreateShop,
                    AppPermissions.UpdateShop,
                    AppPermissions.DeleteShop,
                    AppPermissions.ApproveShop,
                    AppPermissions.SuspendShop,
             
                  // Product Management - Full
                    AppPermissions.ViewAllProducts,
                    AppPermissions.ViewOwnProducts,
                    AppPermissions.ViewPublicProducts,
                    AppPermissions.CreateProduct,
                    AppPermissions.UpdateProduct,
                    AppPermissions.DeleteProduct,
                    AppPermissions.ManageProductMedia,
         
                   // Inventory Management - Full
                    AppPermissions.ViewAllInventory,
                    AppPermissions.ViewOwnInventory,
                    AppPermissions.UpdateInventory,
                    AppPermissions.AdjustStock,
                    AppPermissions.TransferStock,
                    AppPermissions.ViewStockHistory,
                    AppPermissions.ManageWarehouses,
         
         // Order Management - Full
   AppPermissions.ViewAllOrders,
           AppPermissions.ViewShopOrders,
          AppPermissions.ViewOwnOrders,
    AppPermissions.CreateOrder,
        AppPermissions.ProcessOrder,
        AppPermissions.CancelOrder,
      AppPermissions.RefundOrder,
 
    // Discount Management - Full
          AppPermissions.CreatePlatformDiscount,
    AppPermissions.CreateShopDiscount,
          AppPermissions.UpdateDiscount,
           AppPermissions.DeleteDiscount,
  AppPermissions.ViewDiscounts,
         
 // Category & Location - Full
  AppPermissions.ManageCategories,
      AppPermissions.ViewCategories,
       AppPermissions.ManageLocations,
         AppPermissions.ViewLocations,
    
     // Reports & Analytics - Full
      AppPermissions.ViewPlatformReports,
  AppPermissions.ViewShopReports,
   AppPermissions.ViewSalesReports,
           AppPermissions.ExportReports,
    
           // Communication - Full
         AppPermissions.ModerateMessages,
   AppPermissions.ManageMessages,
                    AppPermissions.SendMessages,
      AppPermissions.ViewMessages,
     
            // System - Full
   AppPermissions.ManageSystemSettings,
      AppPermissions.ViewAuditLogs,
             AppPermissions.ManageDatabase,
    AppPermissions.EmergencyControls
    }
            },
     
            // ==================== ADMIN - PLATFORM MANAGEMENT ====================
         {
      AppRoles.Admin, new List<string>
                {
 // User Management
AppPermissions.ViewAllUsers,
              AppPermissions.ViewUser,
      AppPermissions.CreateUser,
  AppPermissions.UpdateUser,
AppPermissions.ManageUserRoles,
   
        // Shop Management
         AppPermissions.ViewAllShops,
     AppPermissions.ApproveShop,
                  AppPermissions.SuspendShop,
   
      // Product Management - View Only
         AppPermissions.ViewAllProducts,
          AppPermissions.ViewPublicProducts,
           
 // Inventory - View Only
          AppPermissions.ViewAllInventory,
                
  // Order Management
    AppPermissions.ViewAllOrders,
          AppPermissions.CancelOrder,
       AppPermissions.RefundOrder,
            
      // Discount Management - Platform
     AppPermissions.CreatePlatformDiscount,
               AppPermissions.UpdateDiscount,
   AppPermissions.DeleteDiscount,
           AppPermissions.ViewDiscounts,
          
  // Category & Location
 AppPermissions.ManageCategories,
         AppPermissions.ViewCategories,
         AppPermissions.ManageLocations,
    AppPermissions.ViewLocations,
             
             // Reports
         AppPermissions.ViewPlatformReports,
         AppPermissions.ExportReports,
         
 // Communication
  AppPermissions.ModerateMessages,
        AppPermissions.ViewMessages,
          
      // System - Limited
     AppPermissions.ViewAuditLogs
          }
      },
        
 // ==================== SHOP OWNER - FULL SHOP CONTROL ====================
            {
      AppRoles.ShopOwner, new List<string>
                {
          // Shop Management - Own Shop
       AppPermissions.ViewOwnShop,
         AppPermissions.CreateShop,
         AppPermissions.UpdateShop,
  AppPermissions.DeleteShop,
      
        // Product Management - Own Products
     AppPermissions.ViewOwnProducts,
            AppPermissions.ViewPublicProducts,
        AppPermissions.CreateProduct,
    AppPermissions.UpdateProduct,
        AppPermissions.DeleteProduct,
   AppPermissions.ManageProductMedia,
       
       // Inventory Management - Own Inventory
              AppPermissions.ViewOwnInventory,
     AppPermissions.UpdateInventory,
 AppPermissions.AdjustStock,
 AppPermissions.TransferStock,
         AppPermissions.ViewStockHistory,
       AppPermissions.ManageWarehouses,
    
          // Order Management - Shop Orders
            AppPermissions.ViewShopOrders,
      AppPermissions.ProcessOrder,
         AppPermissions.CancelOrder,
           AppPermissions.RefundOrder,
             
              // Discount Management - Shop Discounts
        AppPermissions.CreateShopDiscount,
     AppPermissions.UpdateDiscount,
         AppPermissions.DeleteDiscount,
   AppPermissions.ViewDiscounts,
       
           // Category & Location - View Only
  AppPermissions.ViewCategories,
       AppPermissions.ViewLocations,
           
         // Reports - Shop Reports
       AppPermissions.ViewShopReports,
  AppPermissions.ViewSalesReports,
        AppPermissions.ExportReports,
   
           // Communication
  AppPermissions.ManageMessages,
        AppPermissions.SendMessages,
         AppPermissions.ViewMessages
      }
            },
       
        // ==================== SHOP MANAGER - OPERATIONS ====================
   {
             AppRoles.ShopManager, new List<string>
      {
 // Shop - View Only
         AppPermissions.ViewOwnShop,
 
        // Product Management
 AppPermissions.ViewOwnProducts,
         AppPermissions.ViewPublicProducts,
    AppPermissions.CreateProduct,
AppPermissions.UpdateProduct,
            AppPermissions.ManageProductMedia,
             
      // Inventory Management
     AppPermissions.ViewOwnInventory,
   AppPermissions.UpdateInventory,
       AppPermissions.AdjustStock,
                    AppPermissions.ViewStockHistory,
           
         // Order Management
          AppPermissions.ViewShopOrders,
  AppPermissions.ProcessOrder,
     AppPermissions.CancelOrder,
          
          // Discount - Limited
          AppPermissions.CreateShopDiscount,
    AppPermissions.ViewDiscounts,
      
        // Category & Location - View Only
          AppPermissions.ViewCategories,
       AppPermissions.ViewLocations,
     
      // Reports
          AppPermissions.ViewShopReports,
AppPermissions.ViewSalesReports,
          
          // Communication
         AppPermissions.ManageMessages,
       AppPermissions.SendMessages,
  AppPermissions.ViewMessages
             }
        },
            
       // ==================== SELLER - ORDER PROCESSING ====================
    {
      AppRoles.Seller, new List<string>
            {
          // Product - View Only
     AppPermissions.ViewOwnProducts,
        AppPermissions.ViewPublicProducts,
         
     // Inventory - View Only
AppPermissions.ViewOwnInventory,
       
       // Order Management
       AppPermissions.ViewShopOrders,
      AppPermissions.ProcessOrder,
  
          // Discount - View Only
         AppPermissions.ViewDiscounts,
      
        // Category & Location - View Only
     AppPermissions.ViewCategories,
       AppPermissions.ViewLocations,
        
          // Reports - Limited
   AppPermissions.ViewSalesReports,
  
          // Communication
  AppPermissions.SendMessages,
     AppPermissions.ViewMessages
        }
            },
     
         // ==================== CUSTOMER - SHOPPING ====================
          {
                AppRoles.Customer, new List<string>
    {
              // Product - Public Only
       AppPermissions.ViewPublicProducts,
    
            // Order Management - Own Orders
         AppPermissions.CreateOrder,
       AppPermissions.ViewOwnOrders,
      AppPermissions.CancelOrder,
          
         // Category & Location - View
      AppPermissions.ViewCategories,
     AppPermissions.ViewLocations,
       
       // Communication
 AppPermissions.SendMessages
    }
            },
  
            // ==================== GUEST - PUBLIC ACCESS ====================
     {
       AppRoles.Guest, new List<string>
             {
      // Product - Public Only
   AppPermissions.ViewPublicProducts,
          
             // Category & Location - View
          AppPermissions.ViewCategories
     }
     }
   };

        public static List<string> GetPermissionsForRole(string role)
        {
            return RolePermissionMap.TryGetValue(role, out var permissions)
        ? permissions
     : new List<string>();
        }

        public static bool HasPermission(string role, string permission)
        {
            return RolePermissionMap.TryGetValue(role, out var permissions)
                          && permissions.Contains(permission);
        }

        public static bool HasAnyPermission(IEnumerable<string> roles, string permission)
        {
            return roles.Any(role => HasPermission(role, permission));
        }

        public static List<string> GetAllPermissionsForUser(IEnumerable<string> roles)
        {
            return roles.SelectMany(role => GetPermissionsForRole(role))
                .Distinct()
     .ToList();
        }
    }
}
