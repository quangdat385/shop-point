using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;
namespace ShopDev.Domain.Entities
{
    public class UserUserRole
    {
        [Required]
        public long UserId { get; set; }
        [Required]
        public long RoleId { get; set; }

        public UserBase? UserBase { get; set; }
        public UserRole? UserRole { get; set; }
    }
}
