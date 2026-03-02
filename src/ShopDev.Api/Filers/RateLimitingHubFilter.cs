namespace ShopDev.Api.Filers
{
    using System.Collections.Concurrent;
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    /// <summary>
    /// Rate limiting filter for SignalR
    /// </summary>
    public class RateLimitingHubFilter : IHubFilter
    {
        private readonly ConcurrentDictionary<string, Queue<DateTime>> _requestHistory = new();
        private readonly int _maxRequestsPerMinute = 60;
        private readonly ILogger<RateLimitingHubFilter> _logger;

        public RateLimitingHubFilter(ILogger<RateLimitingHubFilter> logger)
        {
            _logger = logger;
        }

        public async ValueTask<object?> InvokeMethodAsync(
            HubInvocationContext invocationContext,
            Func<HubInvocationContext, ValueTask<object?>> next)
        {
            var connectionId = invocationContext.Context.ConnectionId;
            var now = DateTime.UtcNow;

            lock (_requestHistory)
            {
                if (!_requestHistory.ContainsKey(connectionId))
                {
                    _requestHistory[connectionId] = new Queue<DateTime>();
                }

                var history = _requestHistory[connectionId];

                // Remove old requests (older than 1 minute)
                while (history.Count > 0 && (now - history.Peek()).TotalMinutes > 1)
                {
                    history.Dequeue();
                }

                if (history.Count >= _maxRequestsPerMinute)
                {
                    _logger.LogWarning(
                   "Rate limit exceeded for connection {ConnectionId}",
               connectionId);

                    throw new HubException("Rate limit exceeded. Please slow down.");
                }

                history.Enqueue(now);
            }

            return await next(invocationContext);
        }
    }
}
