using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace ShopDev.Api.Configuration
{
    public static class RateLimitingExtensions
    {
        // Register named/global policies with backpressure + Retry-After
        public static IServiceCollection AddRateLimitingPolicies(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                // Per-IP fixed window limiter (global)
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            AutoReplenishment = true,
                            PermitLimit = 20,             // 20 req per second per IP (adjust as needed)
                            Window = TimeSpan.FromSeconds(1),
                            QueueLimit = 0,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        }
                    )
                );

                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                // On rejected: add Retry-After header and short message
                options.OnRejected = async (context, token) =>
                {
                    var response = context.HttpContext.Response;
                    response.StatusCode = StatusCodes.Status429TooManyRequests;

                    // Try to get limiter-suggested retry delay
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    {
                        response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds))
                            .ToString(CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        // Fallback: 1 second
                        response.Headers.RetryAfter = "1";
                    }

                    if (!response.HasStarted)
                    {
                        await response.WriteAsync("Too many requests. Please retry later.", token);
                    }
                };

                // Discount endpoints policy (burst control per IP)
                options.AddPolicy("discounts", ctx =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            AutoReplenishment = true,
                            PermitLimit = 10,              // 10 requests /30s per IP
                            Window = TimeSpan.FromSeconds(30),
                            QueueLimit = 0,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        }
                    )
                );
            });

            return services;
        }

        // Activate middleware
        public static IApplicationBuilder UseRateLimitingPolicies(this IApplicationBuilder app)
        {
            app.UseRateLimiter();
            return app;
        }
    }
}
