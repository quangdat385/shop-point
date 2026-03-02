namespace ShopDev.Application.Shared
{
    public static class AppPermissions
    {
        // User Management
        public const string ViewAllUsers = "Permissions.Users.View.All";
        public const string ViewUser = "Permissions.Users.View";
        public const string CreateUser = "Permissions.Users.Create";
        public const string UpdateUser = "Permissions.Users.Update";
        public const string DeleteUser = "Permissions.Users.Delete";
        public const string ManageUserRoles = "Permissions.Users.ManageRoles";

        // Shop Management
        public const string ViewAllShops = "Permissions.Shops.View.All";
        public const string ViewOwnShop = "Permissions.Shops.View.Own";
        public const string CreateShop = "Permissions.Shops.Create";
        public const string UpdateShop = "Permissions.Shops.Update";
        public const string DeleteShop = "Permissions.Shops.Delete";
        public const string ApproveShop = "Permissions.Shops.Approve";
        public const string SuspendShop = "Permissions.Shops.Suspend";

        // Product Management
        public const string ViewAllProducts = "Permissions.Products.View.All";
        public const string ViewOwnProducts = "Permissions.Products.View.Own";
        public const string ViewPublicProducts = "Permissions.Products.View.Public";
        public const string CreateProduct = "Permissions.Products.Create";
        public const string UpdateProduct = "Permissions.Products.Update";
        public const string DeleteProduct = "Permissions.Products.Delete";
        public const string ManageProductMedia = "Permissions.Products.ManageMedia";

        // Inventory Management
        public const string ViewAllInventory = "Permissions.Inventory.View.All";
        public const string ViewOwnInventory = "Permissions.Inventory.View.Own";
        public const string UpdateInventory = "Permissions.Inventory.Update";
        public const string AdjustStock = "Permissions.Inventory.AdjustStock";
        public const string TransferStock = "Permissions.Inventory.TransferStock";
        public const string ViewStockHistory = "Permissions.Inventory.ViewHistory";
        public const string ManageWarehouses = "Permissions.Inventory.ManageWarehouses";

        // Order Management
        public const string ViewAllOrders = "Permissions.Orders.View.All";
        public const string ViewShopOrders = "Permissions.Orders.View.Shop";
        public const string ViewOwnOrders = "Permissions.Orders.View.Own";
        public const string CreateOrder = "Permissions.Orders.Create";
        public const string ProcessOrder = "Permissions.Orders.Process";
        public const string CancelOrder = "Permissions.Orders.Cancel";
        public const string RefundOrder = "Permissions.Orders.Refund";

        // Discount Management
        public const string CreatePlatformDiscount = "Permissions.Discounts.Create.Platform";
        public const string CreateShopDiscount = "Permissions.Discounts.Create.Shop";
        public const string UpdateDiscount = "Permissions.Discounts.Update";
        public const string DeleteDiscount = "Permissions.Discounts.Delete";
        public const string ViewDiscounts = "Permissions.Discounts.View";

        // Category & Location
        public const string ManageCategories = "Permissions.Categories.Manage";
        public const string ViewCategories = "Permissions.Categories.View";
        public const string ManageLocations = "Permissions.Locations.Manage";
        public const string ViewLocations = "Permissions.Locations.View";

        // Reports & Analytics
        public const string ViewPlatformReports = "Permissions.Reports.View.Platform";
        public const string ViewShopReports = "Permissions.Reports.View.Shop";
        public const string ViewSalesReports = "Permissions.Reports.View.Sales";
        public const string ExportReports = "Permissions.Reports.Export";

        // Communication
        public const string ModerateMessages = "Permissions.Messages.Moderate";
        public const string ManageMessages = "Permissions.Messages.Manage";
        public const string SendMessages = "Permissions.Messages.Send";
        public const string ViewMessages = "Permissions.Messages.View";

        // System
        public const string ManageSystemSettings = "Permissions.System.Settings";
        public const string ViewAuditLogs = "Permissions.System.AuditLogs";
        public const string ManageDatabase = "Permissions.System.Database";
        public const string EmergencyControls = "Permissions.System.Emergency";
    }
}
