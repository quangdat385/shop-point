using Microsoft.AspNetCore.SignalR;
using ShopDev.Application.Interfaces;
using ShopDev.Application.Services;

namespace ShopDev.Api.Configuration
{
    /// <summary>
    /// Extension methods for configuring SignalR
    /// </summary>
    public static class SignalRExtensions
    {
        // Cấu hình giới hạn file upload (có thể đưa vào appsettings.json)
        private const long MaxFileSizeMB = 50; // 50MB
        private const long MaxMessageSize = MaxFileSizeMB * 1024 * 1024;

        /// <summary>
        /// Add SignalR with custom configuration
        /// </summary>
        public static IServiceCollection AddCustomSignalR(this IServiceCollection services)
        {
            services.AddSignalR(options =>
             {
                 // Enable detailed errors in development
                 options.EnableDetailedErrors = true;

                 // Set max message size (50MB để hỗ trợ file upload qua base64)
                 // Base64 tăng kích thước ~33%, nên 50MB cho phép file gốc ~37MB
                 options.MaximumReceiveMessageSize = MaxMessageSize;

                 // Client timeout (60 seconds - tăng để upload file lớn)
                 options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);

                 // Keep alive interval (15 seconds)
                 options.KeepAliveInterval = TimeSpan.FromSeconds(15);

                 // Handshake timeout
                 options.HandshakeTimeout = TimeSpan.FromSeconds(15);

                 // Maximum parallel invocations per client
                 options.MaximumParallelInvocationsPerClient = 1;

                 // Stream buffer capacity
                 options.StreamBufferCapacity = 10;
             });

            // Add connection manager
            services.AddSingleton<IConnectionManager, ConnectionManager>();

            return services;
        }

        /// <summary>
        /// Add SignalR with Redis backplane for scaling (Optional)
        /// </summary>
        //public static IServiceCollection AddCustomSignalRWithRedis(
        //    this IServiceCollection services,
        //    string redisConnectionString)
        //{
        //    services.AddSignalR(options =>
        //    {
        //        options.EnableDetailedErrors = true;
        //        options.MaximumReceiveMessageSize = 1024 * 1024;
        //        options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
        //        options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        //    })
        //    .AddStackExchangeRedis(redisConnectionString, options =>
        //    {
        //        options.Configuration.ChannelPrefix = "ShopDev";
        //    });

        //    services.AddSingleton<IConnectionManager, ConnectionManager>();

        //    return services;
        //}
    }
}

