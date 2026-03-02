namespace ShopDev.Api.Filers
{
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.Extensions.Logging;
    /// <summary>
    /// Hub filters for logging and error handling
    /// </summary>
    public class LoggingHubFilter : IHubFilter
    {
        private readonly ILogger<LoggingHubFilter> _logger;

        public LoggingHubFilter(ILogger<LoggingHubFilter> logger)
        {
            _logger = logger;
        }

        public async ValueTask<object?> InvokeMethodAsync(
            HubInvocationContext invocationContext,
            Func<HubInvocationContext, ValueTask<object?>> next)
        {
            _logger.LogInformation(
                "Invoking hub method {MethodName} on hub {HubName}",
                invocationContext.HubMethodName,
                invocationContext.Hub.GetType().Name);

            try
            {
                return await next(invocationContext);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Exception calling hub method {MethodName}",
                    invocationContext.HubMethodName);
                throw;
            }
        }

        public Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
        {
            _logger.LogInformation(
                "Client connected to hub {HubName} with ConnectionId {ConnectionId}",
                context.Hub.GetType().Name,
                context.Context.ConnectionId);

            return next(context);
        }

        public Task OnDisconnectedAsync(
                HubLifetimeContext context,
                Exception? exception,
                Func<HubLifetimeContext, Exception?, Task> next)
        {
            if (exception != null)
            {
                _logger.LogError(exception,
                    "Client disconnected from hub {HubName} with error",
                    context.Hub.GetType().Name);
            }
            else
            {
                _logger.LogInformation(
                    "Client disconnected from hub {HubName}",
                context.Hub.GetType().Name);
            }

            return next(context, exception);
        }
    }

}
