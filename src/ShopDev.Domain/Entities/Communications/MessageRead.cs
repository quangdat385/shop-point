using System.ComponentModel.DataAnnotations;
using System.Text.Json.Nodes;

namespace ShopDev.Domain.Entities
{
    public class MessageRead
    {
        public long MessageId
        {
            get; set;
        }

        public long UserId
        {
            get; set;
        }
        public Message? Message { get; set; } = null;
        public UserBase? UserBase { get; set; } = null;
        public DateTime ReadedAt { get; set; } = DateTime.UtcNow;
    }
    
}
