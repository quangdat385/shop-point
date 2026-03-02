using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;
using System.ComponentModel;

namespace ShopDev.Domain.Entities
{
    public class UserBase
    {
        public long Id { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
           ErrorMessage = "Email không hợp lệ.")]
        public string UserAccount { get; set; } = string.Empty;
        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
         ErrorMessage = "Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt.")]
        public string UserPassword { get; set; } = string.Empty;
        [MaxLength(50)]
        public string UserSalt { get; set; } = string.Empty;
        public int IsTwoFactorEnabled { get; set; } = 0;
        public DateTime CreatedAt
        {
            get; set;
        }
        public DateTime UpdatedAt
        {
            get; set;
        }

        public List<UserUserRole> UserRoles { get; set; } = new();
        public List<UserMenu> UserMenus { get; set; } = new();
        public UserTwoFactor? UserTwoFactor { get; set; } = null; // Changed from new() to null
        public List<GroupUser> GroupUsers { get; set; } = new();
        public List<SocketInfo> SocketInfos { get; set; } = new(); // Changed from new() to null
        public List<Message> Messages { get; set; } = new();
        public List<MessageRead> MessageReads { get; set; } = new();
        public List<NotificationRead> NotificationReads { get; set; } = new();
        public List<Cart> Carts { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
        public List<Shop>? Shops { get; set; } = null;
        public List<Address> Addresses { get; set; } = new();
        public List<ShopManager> ShopManagers { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();
        public List<UserSession> UserSessions { get; set; } = new();
        public List<ProductRate> ProductRates { get; set; } = new();
        public List<ProductComment> ProductComments { get; set; } = new();
        public List<ProductLike> ProductLikes { get; set; } = new();
        public List<Inventory>? Inventories { get; set; } = null;

    }
}
