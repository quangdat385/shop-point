using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;
namespace ShopDev.Domain.Entities
{
    public class SocketInfo
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long UserId { get; set; }
        public bool Status { get; set; } = false;
        [MaxLength(50)]
        public string? Value { get; set; }
        [MaxLength(50)]
        public string Type { get; set; } = "socket_id";
        [Required]
        public string DeviceId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
