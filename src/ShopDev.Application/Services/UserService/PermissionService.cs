namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        public PermissionService(IPermissionRepository permissionRepository)
        {
            _permissionRepository = permissionRepository;
        }
        public async Task<bool> HasPermissionAsync(long userId, string permissionCode, CancellationToken ct = default)
        {
            return await _permissionRepository.HasPermissionAsync(userId, permissionCode, ct);
        }
        public async Task<List<string>> GetUserPermissionsAsync(long userId, CancellationToken ct = default)
        {
            return await _permissionRepository.GetUserPermissionsAsync(userId, ct);
        }
        public async Task<List<string>> GetRolePermissionsAsync(string roleName, CancellationToken ct = default)
        {
            return await _permissionRepository.GetRolePermissionsAsync(roleName, ct);
        }
        public async Task AssignPermissionToRoleAsync(long roleId, long permissionId, long grantedBy, CancellationToken ct = default)
        {
            await _permissionRepository.AssignPermissionToRoleAsync(roleId, permissionId, grantedBy, ct);
        }
        public async Task RemovePermissionFromRoleAsync(long roleId, long permissionId, CancellationToken ct = default)
        {
            await _permissionRepository.RemovePermissionFromRoleAsync(roleId, permissionId, ct);
        }
    }
}
