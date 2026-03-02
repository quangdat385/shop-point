using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using ShopDev.Domain.Entities;
using ShopDev.Application.Interfaces;
using ShopDev.Application.Models;
using ShopDev.Application.Mapper;

namespace ShopDev.Application.Services
{
    public class ConnectionManager : IConnectionManager
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ConnectionManager> _logger;

        // In-memory cache for fast lookup
        private readonly ConcurrentDictionary<string, long> _connectionToUser;
        private readonly ConcurrentDictionary<long, HashSet<string>> _userToConnections;

        public ConnectionManager(
            IServiceProvider serviceProvider,
            ILogger<ConnectionManager> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _connectionToUser = new ConcurrentDictionary<string, long>();
            _userToConnections = new ConcurrentDictionary<long, HashSet<string>>();
        }

        /// <summary>
        /// Add new connection when user connects
        /// </summary>
        public async Task AddConnectionAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken = default)
        {
            try
            {
                // Add to in-memory cache
                _connectionToUser[connectionInfo.ConnectionId] = connectionInfo.UserId;
                _userToConnections.AddOrUpdate(
                    connectionInfo.UserId,
                     new HashSet<string> { connectionInfo.ConnectionId },
                  (key, existingSet) =>
                      {
                          existingSet.Add(connectionInfo.ConnectionId);
                          return existingSet;
                      });

                // Save to database via repository using scoped service
                using var scope = _serviceProvider.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();

                var socketInfo = new SocketInfo
                {
                    UserId = connectionInfo.UserId,
                    Value = connectionInfo.ConnectionId,
                    Type = connectionInfo.DeviceType ?? "desktop",
                    DeviceId = connectionInfo.DeviceId ?? string.Empty,
                    Status = true,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                await repository.AddConnectionAsync(socketInfo, cancellationToken);

                _logger.LogInformation(
                      "User {UserId} connected with ConnectionId {ConnectionId} from {DeviceType}",
                connectionInfo.UserId, connectionInfo.ConnectionId, connectionInfo.DeviceType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding connection for user {UserId}", connectionInfo.UserId);
                throw;
            }
        }

        /// <summary>
        /// Remove connection when user disconnects
        /// </summary>
        public async Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
        {
            try
            {
                if (_connectionToUser.TryRemove(connectionId, out var userId))
                {
                    // Remove from user connections
                    if (_userToConnections.TryGetValue(userId, out var connections))
                    {
                        connections.Remove(connectionId);

                        // If no more connections, remove user entry
                        if (connections.Count == 0)
                        {
                            _userToConnections.TryRemove(userId, out _);
                        }
                    }

                    // Update database via repository using scoped service
                    using var scope = _serviceProvider.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
                    await repository.RemoveConnectionAsync(connectionId, cancellationToken);

                    _logger.LogInformation(
                     "User {UserId} disconnected with ConnectionId {ConnectionId}",
                      userId, connectionId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing connection {ConnectionId}", connectionId);
                throw;
            }
        }

        /// <summary>
        /// Get all connection IDs for a user
        /// </summary>
        public Task<List<string>> GetUserConnectionsAsync(long userId, CancellationToken cancellationToken = default)
        {
            if (_userToConnections.TryGetValue(userId, out var connections))
            {
                return Task.FromResult(connections.ToList());
            }
            return Task.FromResult(new List<string>());
        }

        /// <summary>
        /// Check if user is online (has active connections)
        /// </summary>
        public Task<bool> IsUserOnlineAsync(long userId, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_userToConnections.ContainsKey(userId));
        }




        /// <summary>
        /// Get list of all online user IDs
        /// </summary>
        public Task<List<long>> GetOnlineUsersAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_userToConnections.Keys.ToList());
        }

        /// <summary>
        /// Update last seen timestamp for user
        /// </summary>
        public async Task UpdateLastSeenAsync(long userId, CancellationToken cancellationToken = default)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
                await repository.UpdateLastSeenAsync(userId, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating last seen for user {UserId}", userId);
            }
        }

        /// <summary>
        /// Get total online users count
        /// </summary>
        public Task<int> GetOnlineCountAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_userToConnections.Count);
        }

        /// <summary>
        /// Get online status for multiple users
        /// </summary>
        public Task<Dictionary<long, bool>> GetUsersOnlineStatusAsync(List<long> userIds, CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<long, bool>();
            foreach (var userId in userIds)
            {
                result[userId] = _userToConnections.ContainsKey(userId);
            }
            return Task.FromResult(result);
        }
        // message methods
        public async Task<MessageResponse> AddMessageAsync(Message message, CancellationToken cancellationToken = default)
        {
            // Save to database via repository using scoped service
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.AddMessageAsync(message, cancellationToken);
            return ToMessageResponseMapper.ToMessageResponse(result);
        }
        public async Task<bool> RemoveMessageAsync(long messageId, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            return await repository.RemoveMessageAsync(messageId, cancellationToken);
        }
        public async Task<MessageReadPayload> MarkReadMessage(MessageRead messageRead, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.MarkReadMessage(messageRead, cancellationToken);
            return new MessageReadPayload
            {
                MessageId = result!.MessageId,
                UserId = result.UserId,
                ReadedAt = result.ReadedAt
            };
        }
        public async Task<GroupResponse> AddGroupAsync(Group group, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.AddGroupAsync(group, cancellationToken);
            return ToGroupResponseMapper.ToGroupResponse(result);
        }
        public async Task<PaginationResponse<GroupResponse>> GetGroupsByUserIdAsync(long userId
            , SortByRequest sortByRequest, int page, int limit, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.GetGroupsByUserIdAsync(userId, sortByRequest, page, limit, cancellationToken);
            return new PaginationResponse<GroupResponse>
            {
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                Items = result.Items.Select(g => ToGroupResponseMapper.ToGroupResponse(g)).ToList()
            };
        }
        public async Task<bool> SoftDeleteGroupAsync(long groupId, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            return await repository.SoftDeleteGroupAsync(groupId, cancellationToken);
        }
        public async Task<GroupUserResponse> AddUserToGroupAsync(GroupUser groupUser, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.AddUserToGroup(groupUser, cancellationToken);
            return ToGroupUserResponseMapper.ToGroupUserResponse(result);
        }
        public async Task<bool> RemoveUserFromGroup(long groupId, long userId, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            return await repository.RemoveUserFromGroup(groupId, userId, cancellationToken);
        }
        public async Task<List<MessageResponse>> GetMessagesByGroupIdAsync(long groupId,
            int page, int limit, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.GetMessagesByGroupIdAsync(groupId, page, limit, cancellationToken);
            return result.Select(m => ToMessageResponseMapper.ToMessageResponse(m)).ToList();
        }
        // Notification methods
        public async Task<NotificationResponse> AddNotification(Notification notification, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.AddNotification(notification, cancellationToken);
            return ToNotificationResponseMapper.ToNotificationResponse(result);
        }
        public async Task<List<NotificationResponse>> GetNotificationsByUser(long userId, int page, int limit, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.GetNotificationsByUser(userId, page, limit, cancellationToken);
            return result.Select(n => ToNotificationResponseMapper.ToNotificationResponse(n)).ToList();
        }
        public async Task<NotificationRead> MarkNotificationAsRead(NotificationRead notificationRead, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.MarkNotificationAsRead(notificationRead, cancellationToken);
            return result;
        }
        public async Task<List<NotificationRead>> MarkAllNotificationAsRead(long userId, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            var result = await repository.MarkAllNotificationsAsRead(userId, cancellationToken);
            return result;
        }
        public async Task<int> CountUnreadNotificationsAsync(long userId, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            return await repository.CountUnreadNotificationsAsync(userId, cancellationToken);
        }
        public async Task<bool> RemoveNotificationAsync(long notificationId, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IConnectionManagerRepository>();
            return await repository.RemoveNotificationAsync(notificationId, cancellationToken);
        }
        // Friend request methods
        public async Task<UserFriendResponse> AddFriendRequestAsync(UserFriend userFriend, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IUserFriendRepository>();
            var result = await repository.AddFriendRequestAsync(userFriend, cancellationToken);
            return ToUserFriendResponseMapper.ToUserFriendResponse(result);
        }
        public async Task<UserFriendResponse> AcceptFriendRequestAsync(long id, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IUserFriendRepository>();
            var result = await repository.AcceptFriendRequestAsync(id, cancellationToken);
            Group group = new Group
            {
                Title = $"group-{id}",
                Description = "Private chat between friends",
                Type = "personal",
            };
            await  AddGroupAsync(group, cancellationToken);
            return ToUserFriendResponseMapper.ToUserFriendResponse(result);
        }
        public async Task<bool> RemoveFriendAsync(long id, CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IUserFriendRepository>();
            return await repository.RemoveFriendAsync(id, cancellationToken);
        }

    }
}
