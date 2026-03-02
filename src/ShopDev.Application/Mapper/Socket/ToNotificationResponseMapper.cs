namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToNotificationResponseMapper
    {
        public static NotificationResponse ToNotificationResponse(this Notification notification)
        {
            return new NotificationResponse
            {
                Id = notification.Id,
                From = notification.From,
                To = notification.To,
                Content = notification.Content,
                NotificationReads = notification.NotificationReads,
                CreatedAt = notification.CreatedAt != default ? notification.CreatedAt : default,
                UpdatedAt = notification.UpdatedAt != default ? notification.UpdatedAt : default,
            };
        }
    }
}
