namespace ShopDev.Domain.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    public class UserSession
    {
        [Key]
        public long Id { get; set; }
        [Required]
        public long UserId { get; set; }
        [Required]
        public string DeviceId { get; set; } = string.Empty;
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
        [Required]
        public string Jti { get; set; } = string.Empty;
        public string? IpAddress { get; set; } = null;
        public bool IsRevoked
        {
            get; set;
        } = false;
        public DateTime CreatedAt
        {
            get; set;
        }
        public DateTime ExpireAt
        {
            get; set;
        } = DateTime.UtcNow.AddDays(30);
        public DateTime LastUsedAt
        {
            get; set;
        }
        public UserBase? UserBase { get; set; } = null;
    }
}
