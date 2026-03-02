using Microsoft.AspNetCore.SignalR;
using ConnectionInfoModel = ShopDev.Application.Models.ConnectionInfo;

namespace ShopDev.Api.Configuration
{
    /// <summary>
    /// Extension methods for SignalR Hub Context
    /// </summary>
    public static class HubContextExtensions
    {
        // NOTE: HubCallerContext already has GetHttpContext() from SignalR.
        // Do NOT create another GetHttpContext extension, it will recurse infinitely.

        /// <summary>
        /// Get query string parameter from Hub Context
        /// </summary>
        public static string? GetQueryParam(this HubCallerContext context, string key)
        {
            var httpContext = context.GetHttpContext();
            return httpContext?.Request.Query[key].ToString();
        }

        /// <summary>
        /// Get User-Agent from Hub Context
        /// </summary>
        public static string? GetUserAgent(this HubCallerContext context)
        {
            var httpContext = context.GetHttpContext();
            return httpContext?.Request.Headers["User-Agent"].ToString();
        }

        /// <summary>
        /// Get IP Address from Hub Context
        /// </summary>
        public static string? GetIpAddress(this HubCallerContext context)
        {
            var httpContext = context.GetHttpContext();
            return httpContext?.Connection.RemoteIpAddress?.ToString();
        }

        /// <summary>
        /// Get Device ID from query string or header
        /// </summary>
        public static string? GetDeviceId(this HubCallerContext context)
        {
            var httpContext = context.GetHttpContext();
            return httpContext?.Request.Headers["X-Device-Id"].ToString() ?? string.Empty;
        }

        /// <summary>
        /// Get Device Type from User-Agent
        /// </summary>
        public static string GetDeviceType(this HubCallerContext context)
        {
            var userAgent = context.GetUserAgent() ?? string.Empty;

            if (userAgent.Contains("Mobile", StringComparison.OrdinalIgnoreCase))
                return "mobile";
            if (userAgent.Contains("Tablet", StringComparison.OrdinalIgnoreCase))
                return "tablet";
            return "desktop";
        }

        /// <summary>
        /// Check if request is from mobile device
        /// </summary>
        public static bool IsMobile(this HubCallerContext context)
        {
            return context.GetDeviceType() == "mobile";
        }

        /// <summary>
        /// Build connection info model from Hub Context
        /// </summary>
        public static ConnectionInfoModel GetConnectionInfo(this HubCallerContext context, long userId)
        {
            return new ConnectionInfoModel
            {
                UserId = userId,
                ConnectionId = context.ConnectionId,
                DeviceId = context.GetDeviceId(),
                DeviceType = context.GetDeviceType(),
                UserAgent = context.GetUserAgent(),
                IpAddress = context.GetIpAddress()
            };
        }
    }
}

