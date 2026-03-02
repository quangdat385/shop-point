using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;
using System.ComponentModel;

namespace ShopDev.Domain.Entities
{
    public class UserMenu
    {
        public long Id
        {
            get; set;
        }
        [MaxLength(255)]
        [Required]
        public string MenuName { get; set; } = string.Empty;
        [MaxLength(255)]
        [Required]
        public string MenuPid { get; set; } = string.Empty;
        [MaxLength(255)]
        [Required]
        public string MenuPrefix { get; set; } = string.Empty;
        [MaxLength(255)]
        [Required]
        public string MenuUrl { get; set; } = string.Empty;
        [Required]
        public long UserCreated
        {
            get; set;
        }
        public DateTime CreatedAt
        {
            get; set;
        }
        public DateTime UpdatedAt
        {
            get; set;
        }

        public UserBase? UserBase
        {
            get; set;
        }
        public List<UserRoleMenu> UserRoleMenus { get; set; } = new();
    }
}
