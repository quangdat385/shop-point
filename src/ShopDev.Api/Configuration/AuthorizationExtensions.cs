using ShopDev.Application.Shared;

namespace ShopDev.Api.Configuration
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
        {
            // ==================== ROLE-BASED POLICIES ====================
            options.AddPolicy("RequireSystemAdmin", policy =>
                policy.RequireRole(AppRoles.SystemAdmin));

            options.AddPolicy("RequireAdmin", policy =>
                policy.RequireRole(AppRoles.Admin, AppRoles.SystemAdmin));

            options.AddPolicy("RequireShopOwner", policy =>
                policy.RequireRole(AppRoles.SystemAdmin, AppRoles.Admin, AppRoles.ShopOwner));

            options.AddPolicy("RequireShopStaff", policy =>
                policy.RequireRole(AppRoles.SystemAdmin, AppRoles.Admin,
                AppRoles.ShopOwner, AppRoles.ShopManager, AppRoles.Seller));

            options.AddPolicy("RequireCustomer", policy =>
                policy.RequireRole(AppRoles.Customer));

            // ==================== PERMISSION-BASED POLICIES ====================
            options.AddPolicy("CanManageProducts", policy =>
                policy.RequireAssertion(context =>
                    context.User.HasPermission(AppPermissions.CreateProduct) ||
                    context.User.HasPermission(AppPermissions.UpdateProduct)));

            options.AddPolicy("CanViewAllOrders", policy =>
                policy.RequireAssertion(context =>
                    context.User.HasPermission(AppPermissions.ViewAllOrders)));

            options.AddPolicy("CanApproveShop", policy =>
                policy.RequireAssertion(context =>
                    context.User.HasPermission(AppPermissions.ApproveShop)));
            });

            return services;
        }
    }
}
