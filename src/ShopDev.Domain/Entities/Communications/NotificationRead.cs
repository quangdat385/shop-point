using System.ComponentModel.DataAnnotations;

namespace ShopDev.Domain.Entities
{
    public class NotificationRead
    {
        public long UserId
        {
            get; set;
        }
        public long NotificationId
        {
            get; set;
        }
        public Notification? Notification
        {
            get; set;
        }= null;
        public UserBase? UserBase
        {
            get; set;
        }= null;
        public DateTime ReadedAt
        {
            get; set;
        }

    }
}
