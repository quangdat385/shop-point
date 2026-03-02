namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;
    public class ToMessageResponseMapper
    {
        public static MessageResponse ToMessageResponse(Message message)
        {
            return new MessageResponse
            {
                Id = message.Id,
                UserId = message.UserId,
                GroupId = message.GroupId,
                Content = message.Content,
                Type = message.Type,
                MessageReads = message.MessageReads,
                FileName = message.FileName != null ? message.FileName : null,
                FileContentType = message.FileContentType != null ? message.FileContentType : null,
                FileSize = message.FileSize != null ? message.FileSize : 0,
                FileUrl = message.FileUrl != null ? message.FileUrl : null,
                CreatedAt = message.CreatedAt,
            };
        }
        public static List<MessageResponse> ToMessagResponseList(List<Message> messages)
        {
            var messageReads = new List<MessageResponse>();
            foreach (var message in messages)
            {
                messageReads.Add(ToMessageResponse(message));
            }
            return messageReads;
        }
    }
}
