namespace ShopDev.Api.Filers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using ShopDev.Application.Interfaces;
    using System;
    using System.Threading.Tasks;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthRefreshTokenCheck : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var authService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();

            var refreshToken = context.HttpContext.Request.Cookies["refresh_token"];
            var deviceId = context.HttpContext.Request.Headers["X-Device-Id"].ToString();
            var userIdStr = context.HttpContext.Request.Headers["X-User-Id"].ToString();

            if (string.IsNullOrEmpty(refreshToken) || string.IsNullOrEmpty(deviceId) || string.IsNullOrEmpty(userIdStr))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    message = "Refresh token, device ID, or user ID is missing"
                });
                return;
            }

            if (!long.TryParse(userIdStr, out var userId))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    message = "Invalid user ID"
                });
                return;
            }

            try
            {
                var (ok,userSession) = await authService.VerifyRefreshTokenAsync(userId, refreshToken, deviceId);

                if (!ok)
                {
                    context.Result = new UnauthorizedObjectResult(new
                    {
                        message = "Invalid refresh token"
                    });
                    return;
                }

                context.HttpContext.Items["user_session"] = userSession;
            }
            catch (Exception ex)
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    message = "Token refresh failed",
                    error = ex.Message
                });
            }
        }
    }
}
