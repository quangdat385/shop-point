using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;
using System.ComponentModel;

namespace ShopDev.Domain.Entities
{
    public class UserRole
    {
        public long Id
        {
            get; set;
        }
        [MaxLength(100)]
        [Required]
        public string RoleName { get; set; } = string.Empty;
        [MaxLength(255)]
        public string? RoleDescription
        {
            get; set;
        }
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

        public List<UserUserRole> UserRoles { get; set; } = new();
        public List<UserRoleMenu> RoleMenus { get; set; } = new();
        public List<RolePermission> RolePermissions { get; set; } = new();
    }
}
