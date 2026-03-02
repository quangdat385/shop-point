namespace ShopDev.Application.Shared
{
    public static class AppRoles
    {
        public const string SystemAdmin = "SystemAdmin";
        public const string Admin = "Admin";
        public const string ShopOwner = "ShopOwner";
        public const string ShopManager = "ShopManager";
        public const string Seller = "Seller";
        public const string Customer = "Customer";
        public const string Guest = "Guest";

        public static readonly List<string> AllRoles = new()
        {
            SystemAdmin, Admin, ShopOwner, ShopManager, Seller, Customer, Guest
  };

        public static readonly List<string> PlatformRoles = new()
        {
         SystemAdmin, Admin
        };

        public static readonly List<string> ShopRoles = new()
        {
            ShopOwner, ShopManager, Seller
        };

        public static bool IsPlatformRole(string role) => PlatformRoles.Contains(role);
        public static bool IsShopRole(string role) => ShopRoles.Contains(role);
    }
}
