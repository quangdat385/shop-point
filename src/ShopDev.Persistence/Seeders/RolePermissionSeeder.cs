using Microsoft.EntityFrameworkCore;
using ShopDev.Domain.Entities;
using ShopDev.Application.Shared;
using ShopDev.Persistence;

namespace ShopDev.Persistence.Seeders
{
    public static class RolePermissionSeeder
    {
        public static async Task SeedRolePermissionsAsync(AppDbContext context)
        {
            if (context.RolePermissions.Any())
            {
                Console.WriteLine("⏭️  Role-Permission mappings already exist. Skipping seed.");
                return;
            }

            Console.WriteLine("🔗 Starting Role-Permission mapping seed...");

            // ==================== LẤY TẤT CẢ ROLES ====================
            var roles = await context.UserRoles.ToDictionaryAsync(r => r.RoleName, r => r.Id);

            if (roles.Count == 0)
            {
                throw new InvalidOperationException("❌ No roles found. Please seed UserRoles first.");
            }

            // ==================== LẤY TẤT CẢ PERMISSIONS ====================
            var permissions = await context.Permissions.ToDictionaryAsync(p => p.PermissionCode, p => p.Id);

            if (permissions.Count == 0)
            {
                throw new InvalidOperationException("❌ No permissions found. Please seed Permissions first.");
            }

            var rolePermissions = new List<RolePermission>();
            var grantedBy = 1L; // System user
            var grantedAt = DateTime.UtcNow;

            // ==================== MAP PERMISSIONS TO ROLES ====================
            foreach (var roleMapping in AppRolePermissions.RolePermissionMap)
            {
                var roleName = roleMapping.Key;
                var permissionCodes = roleMapping.Value;

                if (!roles.TryGetValue(roleName, out var roleId))
                {
                    Console.WriteLine($"   ⚠️  Role '{roleName}' not found. Skipping.");
                    continue;
                }

                Console.WriteLine($"   🔗 Mapping {permissionCodes.Count} permissions to role '{roleName}'...");

                foreach (var permissionCode in permissionCodes)
                {
                    if (permissions.TryGetValue(permissionCode, out var permissionId))
                    {
                        rolePermissions.Add(new RolePermission
                        {
                            RoleId = roleId,
                            PermissionId = permissionId,
                            GrantedBy = grantedBy
                        });
                    }
                    else
                    {
                        Console.WriteLine($"      ⚠️  Permission '{permissionCode}' not found for role '{roleName}'");
                    }
                }
            }

            // ==================== SAVE TO DATABASE ====================
            if (rolePermissions.Any())
            {
                await context.RolePermissions.AddRangeAsync(rolePermissions);
                await context.SaveChangesAsync();
                Console.WriteLine($"✅ Successfully mapped {rolePermissions.Count} role-permission relationships.");
            }
            else
            {
                Console.WriteLine("⚠️  No role-permission mappings to seed.");
            }

            // ==================== SUMMARY ====================
            Console.WriteLine("\n📊 Role-Permission Mapping Summary:");
            foreach (var roleMapping in AppRolePermissions.RolePermissionMap)
            {
                var roleName = roleMapping.Key;
                var permissionCount = roleMapping.Value.Count;
                var mappedCount = rolePermissions.Count(rp =>
                   roles.TryGetValue(roleName, out var rid) && rp.RoleId == rid);

                Console.WriteLine($"   • {roleName,-15}: {mappedCount}/{permissionCount} permissions");
            }
        }
    }
}
