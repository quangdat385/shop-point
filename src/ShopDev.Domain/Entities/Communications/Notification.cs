using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;

namespace ShopDev.Domain.Entities
{
    public class Notification
    {

        public long Id
        {
            get; set;
        }
        [Required]
        public long From
        {
            get; set;
        }
        public long? To
        {
            get; set;
        }
        [Required]
        public string Content
        {
            get; set;
        } = "{}";
        public List<NotificationRead> NotificationReads { get; set; } = new();
        public DateTime CreatedAt
        {
            get; set;
        }
        public DateTime UpdatedAt
        {
            get; set;
        }

    }
}
