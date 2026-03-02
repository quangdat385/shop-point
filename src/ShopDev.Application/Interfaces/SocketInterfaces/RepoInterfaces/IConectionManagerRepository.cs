namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Models;

    public interface IConnectionManagerRepository
    {
        // Connection related methods
        Task AddConnectionAsync(SocketInfo socketInfo, CancellationToken cancellationToken = default);
        Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default);
        Task UpdateLastSeenAsync(long userId, CancellationToken cancellationToken = default);
        // Messaging related methods
        Task<Message> AddMessageAsync(Message message, CancellationToken cancellationToken = default);
        Task<bool> RemoveMessageAsync(long messageId, CancellationToken cancellationToken = default);
        Task<MessageRead?> MarkReadMessage(MessageRead messageRead, CancellationToken cancellationToken = default);
        Task<Group> AddGroupAsync(Group group, CancellationToken cancellationToken = default);
        Task<PaginationResponse<Group>> GetGroupsByUserIdAsync(long userId, SortByRequest sortByRequest, int page, int limit, CancellationToken cancellationToken = default);
        Task<bool> SoftDeleteGroupAsync(long groupId, CancellationToken cancellationToken = default);
        Task<GroupUser> AddUserToGroup(GroupUser groupUser, CancellationToken cancellationToken = default);
        Task<bool> RemoveUserFromGroup(long groupId, long userId, CancellationToken cancellationToken = default);
        Task<List<Message>> GetMessagesByGroupIdAsync(long groupId,int page, int limit, CancellationToken cancellationToken = default);
        // Notification related methods
        Task<Notification> AddNotification(Notification notification, CancellationToken cancellationToken = default);
        Task<List<Notification>> GetNotificationsByUser(long userId,int page, int limit, CancellationToken cancellationToken = default);
        Task<NotificationRead> MarkNotificationAsRead(NotificationRead notificationRead, CancellationToken cancellationToken = default);
        Task<List<NotificationRead>> MarkAllNotificationsAsRead(long userId, CancellationToken cancellationToken = default);
        Task<int> CountUnreadNotificationsAsync(long userId, CancellationToken cancellationToken = default);
        Task<bool> RemoveNotificationAsync(long notificationId, CancellationToken cancellationToken = default);


    }
}
