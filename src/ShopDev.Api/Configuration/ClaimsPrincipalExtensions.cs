using System.Security.Claims;
using ShopDev.Application.Shared;
using ShopDev.Application.Interfaces; // ✅ Thêm

namespace ShopDev.Api.Configuration
{
    public static class ClaimsPrincipalExtensions
    {
        public static long? GetUserId(this ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst("userId")
            ?? user.FindFirst("sub")
             ?? user.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim != null && long.TryParse(userIdClaim.Value, out var userId))
            {
                return userId;
            }
            return null;
        }
        public static string? GetUsername(this ClaimsPrincipal user)
        {
            return user.FindFirst("username")?.Value
                ?? user.FindFirst(ClaimTypes.Name)?.Value;
        }

        public static string? GetEmail(this ClaimsPrincipal user)
        {
            return user.FindFirst("email")?.Value
                    ?? user.FindFirst(ClaimTypes.Email)?.Value;
        }

        public static List<string> GetRoles(this ClaimsPrincipal user)
        {
            return user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        }

        public static bool HasRole(this ClaimsPrincipal user, string role)
        {
            return user.IsInRole(role);
        }

        public static bool HasAnyRole(this ClaimsPrincipal user, params string[] roles)
        {
            return roles.Any(role => user.IsInRole(role));
        }

        public static string? GetClaim(this ClaimsPrincipal user, string claimType)
        {
            return user.FindFirst(claimType)?.Value;
        }

        // ✅ Hardcoded permission check (từ AppRolePermissions)
        public static bool HasPermission(this ClaimsPrincipal user, string permission)
        {
            var roles = user.GetRoles();
            return AppRolePermissions.HasAnyPermission(roles, permission);
        }

        public static List<string> GetPermissions(this ClaimsPrincipal user)
        {
            var roles = user.GetRoles();
            return AppRolePermissions.GetAllPermissionsForUser(roles);
        }

        // ✅ Database permission check (async)
        public static async Task<bool> HasPermissionAsync(
           this ClaimsPrincipal user,
           IPermissionService permissionService,
           string permissionCode)
        {
            var userId = user.GetUserId();
            if (userId == null)
                return false;

            return await permissionService.HasPermissionAsync(userId.Value, permissionCode);
        }

        public static async Task<List<string>> GetPermissionsAsync(
            this ClaimsPrincipal user,
            IPermissionService permissionService)
        {
            var userId = user.GetUserId();
            if (userId == null)
                return new List<string>();

            return await permissionService.GetUserPermissionsAsync(userId.Value);
        }

        public static List<long> GetShopId(this ClaimsPrincipal user)
        {
           return user.FindAll("shopId")
                .Select(c => long.TryParse(c.Value, out var shopId) ? shopId : (long?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .ToList();
        }

        public static bool IsSystemAdmin(this ClaimsPrincipal user)
        {
            return user.IsInRole(AppRoles.SystemAdmin);
        }

        public static bool IsAdmin(this ClaimsPrincipal user)
        {
            return user.HasAnyRole(AppRoles.SystemAdmin, AppRoles.Admin);
        }

        public static bool IsShopOwner(this ClaimsPrincipal user)
        {
            return user.IsInRole(AppRoles.ShopOwner);
        }

        public static bool IsShopStaff(this ClaimsPrincipal user)
        {
            return user.HasAnyRole(AppRoles.ShopOwner, AppRoles.ShopManager, AppRoles.Seller);
        }
    }
}
