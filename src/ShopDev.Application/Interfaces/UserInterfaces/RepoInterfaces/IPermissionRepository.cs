namespace ShopDev.Application.Interfaces
{
    public interface IPermissionRepository
    {
        Task<bool> HasPermissionAsync(long userId, string permissionCode, CancellationToken ct = default);
        Task<List<string>> GetUserPermissionsAsync(long userId, CancellationToken ct = default);
        Task<List<string>> GetRolePermissionsAsync(string roleName, CancellationToken ct = default);
        Task AssignPermissionToRoleAsync(long roleId, long permissionId, long grantedBy, CancellationToken ct = default);
        Task RemovePermissionFromRoleAsync(long roleId, long permissionId, CancellationToken ct = default);
    }
}
