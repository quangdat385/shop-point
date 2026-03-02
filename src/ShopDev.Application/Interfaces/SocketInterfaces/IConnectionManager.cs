namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public interface IConnectionManager
    {
        Task AddConnectionAsync(ConnectionInfo connectionInfo, CancellationToken cancellationToken = default);
        Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default);
        Task<List<string>> GetUserConnectionsAsync(long userId, CancellationToken cancellationToken = default);
        Task<bool> IsUserOnlineAsync(long userId, CancellationToken cancellationToken = default);
        Task<List<long>> GetOnlineUsersAsync(CancellationToken cancellationToken = default);
        Task UpdateLastSeenAsync(long userId, CancellationToken cancellationToken = default);
        Task<int> GetOnlineCountAsync(CancellationToken cancellationToken = default);
        Task<Dictionary<long, bool>> GetUsersOnlineStatusAsync(List<long> userIds, CancellationToken cancellationToken = default);

        // message
        Task<MessageResponse> AddMessageAsync(Message message, CancellationToken cancellationToken = default);
        Task<bool> RemoveMessageAsync(long messageId, CancellationToken cancellationToken = default);
        Task<MessageReadPayload> MarkReadMessage(MessageRead messageRead, CancellationToken cancellationToken = default);
        Task<GroupResponse> AddGroupAsync(Group group, CancellationToken cancellationToken = default);
        Task<PaginationResponse<GroupResponse>> GetGroupsByUserIdAsync(long userId, SortByRequest sortByRequest, int page, int limit, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteGroupAsync(long groupId, CancellationToken cancellationToken = default);
        Task<GroupUserResponse> AddUserToGroupAsync(GroupUser groupUser, CancellationToken cancellationToken = default);
        Task<bool> RemoveUserFromGroup(long groupId, long userId, CancellationToken cancellationToken = default);
        Task<List<MessageResponse>> GetMessagesByGroupIdAsync(long groupId, int page, int limit, CancellationToken cancellationToken = default);
        // Notification related methods
        Task<NotificationResponse> AddNotification(Notification notification, CancellationToken cancellationToken = default);
        Task<List<NotificationResponse>> GetNotificationsByUser(long userId, int page, int limit, CancellationToken cancellationToken = default);
        Task<NotificationRead> MarkNotificationAsRead(NotificationRead notificationRead, CancellationToken cancellationToken = default);
        Task<List<NotificationRead>> MarkAllNotificationAsRead(long userId, CancellationToken cancellationToken = default);
        Task<int> CountUnreadNotificationsAsync(long userId, CancellationToken cancellationToken = default);
        Task<bool> RemoveNotificationAsync(long notificationId, CancellationToken cancellationToken = default);
        // Friend request related methods
        Task<UserFriendResponse> AddFriendRequestAsync(UserFriend userFriend, CancellationToken cancellationToken = default);
        Task<UserFriendResponse> AcceptFriendRequestAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> RemoveFriendAsync(long id, CancellationToken cancellationToken = default);
    }
}
