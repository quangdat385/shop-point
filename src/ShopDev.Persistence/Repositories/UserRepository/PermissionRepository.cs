namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using System.Linq;
    using System;
    public class PermissionRepository : IPermissionRepository
    {
        private readonly AppDbContext _context;
        public PermissionRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> HasPermissionAsync(long userId, string permissionCode, CancellationToken ct = default)
        {
            return await _context.UserUserRoles
                .Where(uur => uur.UserId == userId)
                .Join(_context.RolePermissions, uur => uur.RoleId, rp => rp.RoleId, (uur, rp) => rp)
                .Join(_context.Permissions, rp => rp.PermissionId, p => p.Id, (rp, p) => p)
                .AnyAsync(p => p.PermissionCode == permissionCode && p.IsActive,ct);
        }

        public async Task<List<string>> GetUserPermissionsAsync(long userId, CancellationToken ct = default)
        {
            return await _context.UserUserRoles
                .Where(uur => uur.UserId == userId)
                .Join(_context.RolePermissions, uur => uur.RoleId, rp => rp.RoleId, (uur, rp) => rp)
                .Join(_context.Permissions, rp => rp.PermissionId, p => p.Id, (rp, p) => p)
                .Where(p => p.IsActive)
                .Select(p => p.PermissionCode)
                .Distinct()
                .ToListAsync(ct);
        }

        public async Task<List<string>> GetRolePermissionsAsync(string roleName, CancellationToken ct = default)
        {
            return await _context.UserRoles
                .Where(r => r.RoleName == roleName)
                .SelectMany(r => r.RolePermissions)
                .Select(rp => rp.Permission.PermissionCode)
                .ToListAsync(ct);
        }

        public async Task AssignPermissionToRoleAsync(long roleId, long permissionId, long grantedBy, CancellationToken ct = default)
        {
            var exists = await _context.RolePermissions
                .AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId,ct);

            if (!exists)
            {
                await _context.RolePermissions.AddAsync(new Domain.Entities.RolePermission
                {
                    RoleId = roleId,
                    PermissionId = permissionId,
                    GrantedBy = grantedBy,
                    GrantedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync(ct);
            }
        }
        public async Task RemovePermissionFromRoleAsync(long roleId, long permissionId, CancellationToken ct = default)
        {
            var rolePermission = await _context.RolePermissions
                .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId,ct);

            if (rolePermission != null)
            {
                _context.RolePermissions.Remove(rolePermission);
                await _context.SaveChangesAsync(ct);
            }
        }
    }
}
