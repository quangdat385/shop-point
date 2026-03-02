using Microsoft.AspNetCore.Mvc;
using ShopDev.Api.Configuration;
using ShopDev.Application.Exceptions;
using ShopDev.Application.Shared;
using ShopDev.Application.Interfaces;

namespace ShopDev.Api.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected long? CurrentUserId => User.GetUserId();
        protected string? CurrentUsername => User.GetUsername();
        protected string? CurrentEmail => User.GetEmail();
        protected List<string> CurrentUserRoles => User.GetRoles();
        //protected long? CurrentShopId => User.GetShopId();

        protected bool IsAuthenticated => User.Identity?.IsAuthenticated ?? false;
        protected bool IsSystemAdmin => User.IsSystemAdmin();
        protected bool IsAdmin => User.IsAdmin();
        protected bool IsShopOwner => User.IsShopOwner();
        protected bool IsShopStaff => User.IsShopStaff();

        // ==================== THROW EXCEPTIONS - Middleware sẽ xử lý ====================

        /// <summary>
        /// Throw UnauthorizedAccessException - Middleware xử lý trả về 401
        /// </summary>
        protected void ThrowUnauthorized(string message = "User not authenticated")
        {
            throw new AppValidationException(message, AppErrorCode.UNAUTHENTICATED, 401);
        }

        /// <summary>
        /// Throw ForbiddenException - Middleware xử lý trả về 403
        /// </summary>
        protected void ThrowForbidden(string message = "Access forbidden")
        {
            throw new AppValidationException(message, AppErrorCode.FORBIDDEN, 403);
        }

        /// <summary>
        /// Throw BadRequestException - Middleware xử lý trả về 400
        /// </summary>
        protected void ThrowBadRequest(string message)
        {
            throw new AppValidationException(message, AppErrorCode.BAD_REQUEST, 400);
        }

        /// <summary>
        /// Throw NotFoundException - Middleware xử lý trả về 404
        /// </summary>
        protected void ThrowNotFound(string message = "Resource not found")
        {
            throw new AppValidationException(message, AppErrorCode.NOT_FOUND, 404);
        }

        // ==================== PERMISSION CHECKS ====================

        /// <summary>
        /// Hardcoded permission check (từ AppRolePermissions)
        /// </summary>
        protected bool HasPermission(string permission)
        {
            return User.HasPermission(permission);
        }

        /// <summary>
        /// Get all permissions từ hardcoded mapping
        /// </summary>
        protected List<string> GetCurrentPermissions()
        {
            return User.GetPermissions();
        }

        /// <summary>
        /// Database permission check (async)
        /// </summary>
        protected async Task<bool> HasPermissionAsync(IPermissionService permissionService, string permission)
        {
            return await User.HasPermissionAsync(permissionService, permission);
        }

        /// <summary>
        /// Get all permissions từ database
        /// </summary>
        protected async Task<List<string>> GetCurrentPermissionsAsync(IPermissionService permissionService)
        {
            return await User.GetPermissionsAsync(permissionService);
        }

        // ==================== VALIDATION HELPERS ====================

        /// <summary>
        /// Validate user đã authenticated, throw exception nếu chưa
        /// </summary>
        protected void ValidateAuthentication()
        {
            if (!IsAuthenticated || CurrentUserId == null)
                ThrowUnauthorized();
        }

        /// <summary>
        /// Validate permission (hardcoded), throw exception nếu không có quyền
        /// </summary>
        protected void ValidatePermission(string permission)
        {
            ValidateAuthentication();

            if (!HasPermission(permission))
                ThrowForbidden($"You don't have permission: {permission}");
        }

        /// <summary>
        /// Validate permission (database), throw exception nếu không có quyền
        /// </summary>
        protected async Task ValidatePermissionAsync(IPermissionService permissionService, string permission)
        {
            ValidateAuthentication();

            if (!await HasPermissionAsync(permissionService, permission))
                ThrowForbidden($"You don't have permission: {permission}");
        }
    }
}
