using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;

namespace ShopDev.Domain.Entities
{
    public class GroupUser
    {
        [Required]
        public long GroupId
        {
            get; set;
        }
        [Required]
        public long UserId
        {
            get; set;
        }
        [MaxLength(255)]
        public string NickName { get; set; } = string.Empty;
        public string Avatar { get; set; } = string.Empty;
        public bool IsDeleted { get; set; } = false;
        public string? LastMessage
        {
            get; set;
        }
        public Group? Group { get; set; } = null!;
        public UserBase? UserBase { get; set; } = null;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt
        {
            get; set;
        }
    }
}
