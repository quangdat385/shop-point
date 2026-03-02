namespace ShopDev.Api.Hubs
{
    using Microsoft.AspNetCore.SignalR;
    using Microsoft.AspNetCore.Authorization;
    using ShopDev.Application.Interfaces;
    using ShopDev.Api.DTOs;
    using ShopDev.Api.Configuration;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using Microsoft.AspNetCore.Hosting;

    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IConnectionManager _connectionManager;
        private readonly ILogger<ChatHub> _logger;
        private readonly IWebHostEnvironment _environment;

        public ChatHub(
            IConnectionManager connectionManager,
            ILogger<ChatHub> logger,
            IWebHostEnvironment environment)
        {
            _connectionManager = connectionManager;
            _logger = logger;
            _environment = environment;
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

            // Get connection info using extensions
            var connectionInfo = Context.GetConnectionInfo(userId.Value);

            // Add connection to manager
            await _connectionManager.AddConnectionAsync(connectionInfo);
            var groups = await _connectionManager.GetGroupsByUserIdAsync(userId.Value, new SortByRequest
            {
                Field = "created_at",
                Order = "desc"
            }, 1, 100);

            // Add user to their groups
            foreach (var group in groups.Items)
            {
                await JoinGroup(group.Id);
            }
            // Notify others that user is online
            await Clients.Others.SendAsync("UserOnline", new OnlineStatusPayload
            {
                UserId = userId.Value,
                IsOnline = true,
                LastSeen = DateTime.UtcNow,
                DeviceType = connectionInfo.DeviceType
            });

            _logger.LogInformation(
                "User {UserId} connected with ConnectionId {ConnectionId} from {DeviceType}",
                userId, Context.ConnectionId, connectionInfo.DeviceType);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.GetUserId();
            if (userId != null)
            {
                await _connectionManager.RemoveConnectionAsync(Context.ConnectionId);

                // Check if user still has other connections
                var isStillOnline = await _connectionManager.IsUserOnlineAsync(userId.Value);
                var groups = await _connectionManager.GetGroupsByUserIdAsync(userId.Value, new SortByRequest
                {
                    Field = "created_at",
                    Order = "desc"
                }, 1, 100);


                foreach (var group in groups.Items)
                {
                    await LeaveGroup(group.Id);
                }

                if (!isStillOnline)
                {
                    // Notify others that user is offline
                    await Clients.Others.SendAsync("UserOffline", new OnlineStatusPayload
                    {
                        UserId = userId.Value,
                        IsOnline = false,
                        LastSeen = DateTime.UtcNow
                    });
                }

                _logger.LogInformation("User {UserId} disconnected", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // =============== SEND MESSAGE ===============
        public async Task SendMessage(MessageRequestDto dto)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            var senderName = Context.User!.GetUsername() ?? "Unknown";
            Console.WriteLine($"UserId: {dto.UserId}");
            if (dto.UserId != senderId)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to send message on behalf of User {ImpersonatedUserId}",
                    senderId, dto.UserId);
                throw new HubException("You can only send messages on your own behalf.");
            }
            // Create message payload
            var messagePayload = new Message
            {
                UserId = dto.UserId,
                GroupId = dto.GroupId,
                Content = dto.Content,
                Type = dto.Type,
            };
            var message = await _connectionManager.AddMessageAsync(messagePayload);
            // Group message
            await Clients.Group($"Group_{dto.GroupId}")
                .SendAsync("ReceiveMessage", message);

            // Send confirmation to sender
            await Clients.Caller.SendAsync("MessageSent", messagePayload);
        }
        // =============== SEND FILE MESSAGE ===============
        // Giới hạn file size (MB) - phải nhỏ hơn MaximumReceiveMessageSize trong SignalRExtensions
        private const long MaxFileSizeMB = 37; // ~37MB (vì base64 tăng 33%)
        private const long MaxFileSizeBytes = MaxFileSizeMB * 1024 * 1024;

        public async Task SendFileMessage(MessageFileRequestDto dto)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            var senderName = Context.User!.GetUsername() ?? "Unknown";

            if (dto.UserId != senderId)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to send file on behalf of User {ImpersonatedUserId}",
                    senderId, dto.UserId);
                throw new HubException("You can only send files on your own behalf.");
            }
            if (dto.Type != "file")
            {
                _logger.LogWarning(
                    "User {UserId} attempted to send file with invalid type {MessageType}",
                    senderId, dto.Type);
                throw new HubException("Invalid message type for file message.");
            }
            if (string.IsNullOrEmpty(dto.Base64Data))
            {
                _logger.LogWarning(
                    "User {UserId} attempted to send file with empty data",
                    senderId);
                throw new HubException("File data cannot be empty.");
            }

            // Kiểm tra kích thước file từ client gửi lên
            if (dto.FileSize > MaxFileSizeBytes)
            {
                _logger.LogWarning(
                    "User {UserId} attempted to send file exceeding max size: {FileSize} bytes",
                    senderId, dto.FileSize);
                throw new HubException($"File size exceeds maximum allowed size of {MaxFileSizeMB}MB.");
            }

            // Remove base64 prefix if present (e.g., "data:image/png;base64,")
            var base64Data = dto.Base64Data;
            var commaIndex = base64Data.IndexOf(',');
            if (commaIndex >= 0)
            {
                base64Data = base64Data[(commaIndex + 1)..];
            }

            // Decode base64 to bytes
            byte[] fileBytes;
            try
            {
                fileBytes = Convert.FromBase64String(base64Data);
            }
            catch (FormatException)
            {
                _logger.LogWarning(
                    "User {UserId} provided invalid base64 data for file",
                    senderId);
                throw new HubException("Invalid base64 data for file.");
            }

            // Kiểm tra lại kích thước sau khi decode
            if (fileBytes.Length > MaxFileSizeBytes)
            {
                _logger.LogWarning(
                    "User {UserId} file size after decode exceeds max: {FileSize} bytes",
                    senderId, fileBytes.Length);
                throw new HubException($"File size exceeds maximum allowed size of {MaxFileSizeMB}MB.");
            }

            // Create uploads directory using ContentRootPath
            var uploadRoot = Path.Combine(_environment.ContentRootPath, "wwwroot", "uploads");
            if (!Directory.Exists(uploadRoot))
                Directory.CreateDirectory(uploadRoot);

            // Generate unique filename
            var fileExtension = Path.GetExtension(dto.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadRoot, uniqueFileName);

            // Save file to disk
            await File.WriteAllBytesAsync(filePath, fileBytes);

            // Generate URL for the file
            var fileUrl = $"/uploads/{uniqueFileName}";

            // Create message payload
            var messagePayload = new Message
            {
                UserId = senderId,
                GroupId = dto.GroupId,
                Content = dto.FileName, // Giữ tên file gốc trong Content
                Type = dto.Type,
                FileName = dto.FileName, // Tên file gốc
                FileContentType = dto.ContentType,
                FileSize = fileBytes.Length,
                FileUrl = fileUrl
            };

            var message = await _connectionManager.AddMessageAsync(messagePayload);

            // Send to group
            await Clients.Group($"Group_{dto.GroupId}")
                .SendAsync("ReceiveMessage", message);

            // Send confirmation to sender
            await Clients.Caller.SendAsync("MessageSent", message);

            _logger.LogInformation(
                "User {UserId} sent file {FileName} ({FileSize} bytes) to group {GroupId}",
                senderId, dto.FileName, fileBytes.Length, dto.GroupId);
        }
        // =============== AddFriendRequest ===============
        public async Task AddFriendRequest(long friendUserId)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            UserFriend userFriend = new UserFriend
            {
                UserId = senderId,
                FriendId = friendUserId
            };
            var friendRequest = await _connectionManager.AddFriendRequestAsync(userFriend);
            // Notify the friend about the friend request
            var friendConnections = await _connectionManager.GetUserConnectionsAsync(friendUserId);
            foreach (var connectionId in friendConnections)
            {
                await Clients.Client(connectionId)
                    .SendAsync("FriendRequestReceived", friendRequest);
            }
        }
        // =============== ACCEPT FRIEND REQUEST ===============
        public async Task AcceptFriendRequest(long requestId)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            var userName = Context.User!.GetUsername() ?? "Unknown";
            var result = await _connectionManager.AcceptFriendRequestAsync(requestId);
            if (result != null)
            {
                // Notify the requester about the acceptance
                // For simplicity, assuming we can get the requesterId from the requestId
                // In a real implementation, you would fetch the UserFriend entity to get the requesterId
                // Here, we will just log the acceptance
                _logger.LogInformation(
                    "User {UserId} accepted friend request {RequestId}",
                    senderId, requestId);
                

                var requesterConnections = await _connectionManager.GetUserConnectionsAsync(result.UserId);
                foreach (var connectionId in requesterConnections)
                {
                    await Clients.Client(connectionId)
                        .SendAsync("FriendRequestAccepted", $"Bạn và {userName} đã trở thành bạn bè");
                }
                await Clients.Caller
                    .SendAsync("FriendRequestAccepted", $"Bạn đã chấp nhận lời mời kết bạn từ người dùng {result.UserId}");

            }
        }
        // =============== REMOVE FRIEND ===============
        public async Task RemoveFriend(long friendRequestId)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            var result = await _connectionManager.RemoveFriendAsync(friendRequestId);
            if (result)
            {
                // Notify the friend about the removal
                // For simplicity, assuming we can get the friendId from the requestId
                // In a real implementation, you would fetch the UserFriend entity to get the friendId
                // Here, we will just log the removal
                _logger.LogInformation(
                    "User {UserId} removed friend request {RequestId}",
                    senderId, friendRequestId);
                await Clients.Caller
                    .SendAsync("FriendRemoved", $"Bạn đã hủy kết bạn thành công");
            }
        }
        // =============== TYPING INDICATOR ===============
        public async Task StartTyping(long groupId)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            var senderName = Context.User!.GetUsername() ?? "Unknown";

            var typingPayload = new TypingPayload
            {
                UserId = senderId,
                UserName = senderName,
                GroupId = groupId,
                IsTyping = true
            };

            await Clients.Group($"Group_{groupId}")
                .SendAsync("UserTyping", typingPayload);
        }

        public async Task StopTyping(long groupId)
        {
            var senderId = Context.User!.GetUserId()!.Value;
            var senderName = Context.User!.GetUsername() ?? "Unknown";

            var typingPayload = new TypingPayload
            {
                UserId = senderId,
                UserName = senderName,
                GroupId = groupId,
                IsTyping = false
            };


            await Clients.Group($"Group_{groupId}")
                .SendAsync("UserStoppedTyping", typingPayload);
        }

        // =============== READ RECEIPT ===============
        public async Task MarkMessageAsRead(long messageId)
        {
            var userId = Context.User!.GetUserId()!.Value;
            var connectionInfo = Context.GetConnectionInfo(userId);

            var readReceipt = new MessageRead
            {
                MessageId = messageId,
                UserId = userId,
            };
            var messageRead = await _connectionManager.MarkReadMessage(readReceipt);
            // Notify message sender
            await Clients.User(connectionInfo.ConnectionId)
                .SendAsync("MessageRead", messageRead);
        }

        // =============== GROUP MANAGEMENT ===============
        public async Task JoinGroup(long groupId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Group_{groupId}");

            var userId = Context.User!.GetUserId()!.Value;
            var username = Context.User!.GetUsername() ?? "Unknown";

            // Notify group members
            await Clients.Group($"Group_{groupId}").SendAsync("UserJoinedGroup", new GroupActivityPayload
            {
                GroupId = groupId,
                ActivityType = "user_joined",
                UserId = userId,
                Username = username,
                Timestamp = DateTime.UtcNow
            });

            _logger.LogInformation("User {UserId} joined group {GroupId}", userId, groupId);
        }

        public async Task LeaveGroup(long groupId)
        {
            var userId = Context.User!.GetUserId()!.Value;
            var username = Context.User!.GetUsername() ?? "Unknown";

            // Notify group members before leaving
            await Clients.Group($"Group_{groupId}").SendAsync("UserLeftGroup", new GroupActivityPayload
            {
                GroupId = groupId,
                ActivityType = "user_left",
                UserId = userId,
                Username = username,
                Timestamp = DateTime.UtcNow
            });

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Group_{groupId}");

            _logger.LogInformation("User {UserId} left group {GroupId}", userId, groupId);
        }

        // =============== ONLINE STATUS ===============
        public async Task GetOnlineUsers(List<long> userIds)
        {
            var onlineStatus = await _connectionManager.GetUsersOnlineStatusAsync(userIds);

            await Clients.Caller.SendAsync("OnlineUsersStatus", onlineStatus);
        }

        public async Task GetOnlineCount()
        {
            var count = await _connectionManager.GetOnlineCountAsync();

            await Clients.Caller.SendAsync("OnlineCount", new
            {
                count
            });
        }
    }
}
