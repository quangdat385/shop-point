namespace ShopDev.Api.Hubs
{
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.AspNetCore.Authorization;
    using ShopDev.Application.Interfaces;
    using ShopDev.Api.DTOs;
    using ShopDev.Application.Models;
    using ShopDev.Api.Configuration;
    using ShopDev.Domain.Entities;

    [Authorize]
    public class NotificationHub : Hub
    {
        private readonly IConnectionManager _connectionManager;
        private readonly ILogger<NotificationHub> _logger;

        public NotificationHub(
                IConnectionManager connectionManager,
                ILogger<NotificationHub> logger)
        {
            _connectionManager = connectionManager;
            _logger = logger;
        }

        // =============== CONNECTION MANAGEMENT ===============
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.GetUserId();
            if (userId == null)
            {
                Context.Abort();
                return;
            }

            // Join user's personal notification channel
            await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");

            // Join shop channel if user is shop staff
            var shopIds = Context.User?.GetShopId() ?? new List<long>();
            if (shopIds.Count > 0)
            {
                foreach (var shopId in shopIds)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"Shop_{shopId}");
                    _logger.LogInformation(
                        "User {UserId} joined shop notification channel {ShopId}",
                        userId, shopId);
                }
            }

            // Join admin channel if user is admin
            if (Context.User?.IsAdmin() == true)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admin");
                _logger.LogInformation("User {UserId} joined admin notification channel", userId);
            }

            _logger.LogInformation("User {UserId} connected to NotificationHub", userId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.GetUserId();
            if (userId != null)
            {
                _logger.LogInformation("User {UserId} disconnected from NotificationHub", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // =============== MARK AS READ ===============
        public async Task MarkNotificationAsRead(long notificationId)
        {
            var userId = Context.User!.GetUserId()!.Value;

            // TODO: Update notification in database
            var notificationRead = new NotificationRead
            {
                NotificationId = notificationId,
                UserId = userId,
            };
            var result = await _connectionManager.MarkNotificationAsRead(notificationRead);

            await Clients.Caller.SendAsync("NotificationMarkedAsRead", result);

            _logger.LogInformation(
            "User {UserId} marked notification {NotificationId} as read",
                userId, notificationId);
        }

        public async Task MarkAllAsRead()
        {
            var userId = Context.User!.GetUserId()!.Value;

            // TODO: Update all notifications in database
            var result = await _connectionManager.MarkAllNotificationAsRead(userId);
            await Clients.Caller.SendAsync("AllNotificationsMarkedAsRead", result);
            _logger.LogInformation("User {UserId} marked all notifications as read", userId);
        }

        // =============== GET UNREAD COUNT ===============
        public async Task GetUnreadCount()
        {
            var userId = Context.User!.GetUserId()!.Value;

            // TODO: Get count from database
            var count = _connectionManager.CountUnreadNotificationsAsync(userId);

            await Clients.Caller.SendAsync("UnreadNotificationCount", new
            {
                userId,
                count
            });
        }

        // =============== SUBSCRIBE TO TOPICS ===============
        public async Task SubscribeToTopic(string topic)
        {
            var userId = Context.User!.GetUserId()!.Value;

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Topic_{topic}");

            _logger.LogInformation("User {UserId} subscribed to topic {Topic}", userId, topic);
        }

        public async Task UnsubscribeFromTopic(string topic)
        {
            var userId = Context.User!.GetUserId()!.Value;

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Topic_{topic}");

            _logger.LogInformation("User {UserId} unsubscribed from topic {Topic}", userId, topic);
        }

        // =============== HELPER METHODS FOR SENDING NOTIFICATIONS ===============
        // These methods are called from server-side services, not from client

        /// <summary>
        /// Send notification to specific user
        /// </summary>
        public async Task SendToUser(NotificationRequestDto notification)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            if (senderId != notification.From)
            {
                _logger.LogWarning(
                    "User {SenderId} attempted to send notification on behalf of {FromId}",
                    senderId, notification.From);
                throw new UnauthorizedAccessException("Cannot send notification on behalf of another user.");
            }
            Notification noti = new Notification
            {
                From = notification.From,
                To = notification.To,
                Content = notification.Content,
            };
            var result = await _connectionManager.AddNotification(noti);
            await Clients.Caller.SendAsync("NotificationSent", result);
            await Clients.Group($"User_{notification.To}")
                         .SendAsync("ReceiveNotification", result);
        }

        /// <summary>
        /// Send notification to all users in a shop
        /// </summary>
        public async Task SendToShop(long shopId, NotificationRequestDto notification)
        {
            await Clients.Group($"Shop_{shopId}")
                         .SendAsync("ReceiveNotification", notification);
        }
        /// <summary>
        /// Send notification to all admins
        /// </summary>
        public async Task SendToAdmins(NotificationRequestDto notification)
        {
            await Clients.Group("Admin")
                         .SendAsync("ReceiveNotification", notification);
        }

        /// <summary>
        /// Broadcast notification to all connected users
        /// </summary>
        public async Task BroadcastToAll(NotificationRequestDto notification)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            if (senderId != notification.From)
            {
                _logger.LogWarning(
                    "User {SenderId} attempted to send notification on behalf of {FromId}",
                    senderId, notification.From);
                throw new UnauthorizedAccessException("Cannot send notification on behalf of another user.");
            }
            Notification noti = new Notification
            {
                From = notification.From,
                To = null,
                Content = notification.Content
            };
            var result = await _connectionManager.AddNotification(noti);
            await Clients.Caller.SendAsync("NotificationSent", result);
            await Clients.All.SendAsync("ReceiveNotification", result);
        }
    }
}
