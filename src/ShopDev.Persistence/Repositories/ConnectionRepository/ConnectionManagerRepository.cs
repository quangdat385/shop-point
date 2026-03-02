namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using ShopDev.Application.Models;

    public class ConnectionManagerRepository : IConnectionManagerRepository
    {
        private readonly AppDbContext _db;

        public ConnectionManagerRepository(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Add new connection to database
        /// </summary>
        public async Task AddConnectionAsync(SocketInfo socketInfo, CancellationToken cancellationToken = default)
        {
            var socket = await _db.SocketInfos.FirstOrDefaultAsync(s => s.UserId == socketInfo.UserId && s.DeviceId == socketInfo.DeviceId, cancellationToken);
            if (socket != null)
            {
                socket.Status = true;
                socket.Value = socketInfo.Value;
                _db.SocketInfos.Update(socket);
                await _db.SaveChangesAsync(cancellationToken);
            }
            else
            {
                _db.SocketInfos.Update(socketInfo);
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Remove connection from database (mark as offline)
        /// </summary>
        public async Task RemoveConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
        {
            var socketInfo = await _db.SocketInfos
       .FirstOrDefaultAsync(s => s.Value == connectionId, cancellationToken);

            if (socketInfo != null)
            {
                socketInfo.Status = false;
                socketInfo.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Update last seen timestamp for all active connections of a user
        /// </summary>
        public async Task UpdateLastSeenAsync(long userId, CancellationToken cancellationToken = default)
        {
            var connections = await _db.SocketInfos
                .Where(s => s.UserId == userId && s.Status)
                .ToListAsync(cancellationToken);

            foreach (var connection in connections)
            {
                connection.UpdatedAt = DateTime.Now;
            }

            if (connections.Any())
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
        }

        /// <summary>
        /// Get all active connections for a user
        /// </summary>
        public async Task<List<SocketInfo>> GetUserConnectionsAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _db.SocketInfos
                            .Where(s => s.UserId == userId && s.Status)
                            .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Clean up stale connections (inactive for more than specified minutes)
        /// </summary>
        public async Task CleanupStaleConnectionsAsync(int staleMinutes = 30, CancellationToken cancellationToken = default)
        {
            var cutoffTime = DateTime.UtcNow.AddMinutes(-staleMinutes);

            var staleConnections = await _db.SocketInfos
                                            .Where(s => s.Status && s.UpdatedAt < cutoffTime)
                                            .ToListAsync(cancellationToken);

            foreach (var connection in staleConnections)
            {
                connection.Status = false;
            }

            if (staleConnections.Any())
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
        }
        public async Task<Message> AddMessageAsync(Message message, CancellationToken cancellationToken = default)
        {
            _db.Messages.Add(message);
            await _db.SaveChangesAsync(cancellationToken);
            return message;
        }
        public async Task<bool> RemoveMessageAsync(long messageId, CancellationToken cancellationToken = default)
        {
            var message = await _db.Messages.FindAsync(new object[] { messageId }, cancellationToken);
            if (message != null)
            {
                _db.Messages.Remove(message);
                await _db.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }
        public async Task<MessageRead?> MarkReadMessage(MessageRead messageRead, CancellationToken cancellationToken = default)
        {
            var message = await _db.Messages.FindAsync(new object[] { messageRead.MessageId }, cancellationToken);
            if (message != null)
            {
                _db.MessageReads.Add(messageRead);
                await _db.SaveChangesAsync(cancellationToken);
                return messageRead;
            }
            return null;
        }
        public async Task<Group> AddGroupAsync(Group group, CancellationToken cancellationToken = default)
        {
            _db.Groups.Add(group);
            await _db.SaveChangesAsync(cancellationToken);
            return group;
        }
        public async Task<PaginationResponse<Group>> GetGroupsByUserIdAsync(
            long userId,
            SortByRequest sortByRequest,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            // Build query from GroupUsers and project to Group; guard against null Group
            IQueryable<Group> query = _db.GroupUsers
                .Where(gu => gu.UserId == userId && gu.Group != null && !gu.Group.IsDeleted)
                .Select(gu => gu.Group!);


            if (sortByRequest != null)
            {
                var ascending = string.Equals(sortByRequest.Order, "asc", StringComparison.OrdinalIgnoreCase);
                switch (sortByRequest.Field)
                {
                    case "Id":
                        query = ascending ? query.OrderBy(gr => gr.Id) : query.OrderByDescending(gr => gr.Id);
                        break;
                    case "Title":
                        query = ascending ? query.OrderBy(gr => gr.Title) : query.OrderByDescending(gr => gr.Title);
                        break;
                    case "CreatedAt":
                        query = ascending ? query.OrderBy(gr => gr.CreatedAt) : query.OrderByDescending(gr => gr.CreatedAt);
                        break;
                    case "UpdatedAt":
                        query = ascending ? query.OrderBy(gr => gr.UpdatedAt) : query.OrderByDescending(gr => gr.UpdatedAt);
                        break;
                    default:
                        // Unknown field: no-op
                        break;
                }
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling((double)totalItems / limit);

            return new PaginationResponse<Group>
            {
                CurrentPage = page,
                PageSize = limit,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            };
        }
        public async Task<bool> SoftDeleteGroupAsync(long groupId, CancellationToken cancellationToken = default)
        {
            var group = await _db.Groups.FindAsync(new object[] { groupId }, cancellationToken);
            if (group != null)
            {
                group.IsDeleted = true;
                _db.Groups.Update(group);
                await _db.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }
        public async Task<GroupUser> AddUserToGroup(GroupUser groupUser, CancellationToken cancellationToken = default)
        {
            _db.GroupUsers.Add(groupUser);
            await _db.SaveChangesAsync(cancellationToken);
            return groupUser;
        }
        public async Task<bool> RemoveUserFromGroup(long groupId, long userId, CancellationToken cancellationToken = default)
        {
            var groupUser = await _db.GroupUsers
                                     .FirstOrDefaultAsync(gu => gu.GroupId == groupId && gu.UserId == userId, cancellationToken);
            if (groupUser != null)
            {
                _db.GroupUsers.Remove(groupUser);
                await _db.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }
        public async Task<List<Message>> GetMessagesByGroupIdAsync(
            long groupId,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var messages = await _db.Groups
                                 .Where(g => g.Id == groupId && !g.IsDeleted)
                                 .Include(g => g.Messages)
                                 .ThenInclude(m => m.MessageReads)
                                 .SelectMany(g => g.Messages)
                                 .OrderByDescending(m => m.CreatedAt)
                                 .Skip((page - 1) * limit)
                                 .Take(limit)
                                 .ToListAsync(cancellationToken);
            return messages;
        }
        public async Task<Notification> AddNotification(Notification notification, CancellationToken cancellationToken = default)
        {
            _db.Notifications.Add(notification);
            await _db.SaveChangesAsync(cancellationToken);
            return notification;
        }
        public async Task<List<Notification>> GetNotificationsByUser(long userId, int page, int limit, CancellationToken cancellationToken = default)
        {
            var notifications = await _db.Notifications
                                         .Where(n => n.To == userId)
                                         .Include(n => n.NotificationReads)
                                         .OrderByDescending(n => n.CreatedAt)
                                         .Skip((page - 1) * limit)
                                         .Take(limit)
                                         .ToListAsync(cancellationToken);
            return notifications;
        }
        public async Task<NotificationRead> MarkNotificationAsRead(NotificationRead notificationRead, CancellationToken cancellationToken = default)
        {
            _db.NotificationReads.Add(notificationRead);
            await _db.SaveChangesAsync(cancellationToken);
            return notificationRead;
        }
        public async Task<List<NotificationRead>> MarkAllNotificationsAsRead(long userId, CancellationToken cancellationToken = default)
        {
            var unreadNotifications = await _db.Notifications
                                               .Where(n => n.To == userId &&
                                                           !_db.NotificationReads.Any(nr => nr.NotificationId == n.Id && nr.UserId == userId))
                                               .ToListAsync(cancellationToken);
            var notificationReads = unreadNotifications.Select(n => new NotificationRead
            {
                NotificationId = n.Id,
                UserId = userId,
            }).ToList();
            _db.NotificationReads.AddRange(notificationReads);
            await _db.SaveChangesAsync(cancellationToken);
            return notificationReads;
        }
        public async Task<int> CountUnreadNotificationsAsync(long userId, CancellationToken cancellationToken = default)
        {
            var count = await _db.Notifications
                                 .Where(n => n.To == userId &&
                                             !_db.NotificationReads.Any(nr => nr.NotificationId == n.Id && nr.UserId == userId))
                                 .CountAsync(cancellationToken);
            return count;
        }
        public async Task<bool> RemoveNotificationAsync(long notificationId, CancellationToken cancellationToken = default)
        {
            var notification = await _db.Notifications.FindAsync(new object[] { notificationId }, cancellationToken);
            if (notification != null)
            {
                _db.Notifications.Remove(notification);
                await _db.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;

        }
    }
}
