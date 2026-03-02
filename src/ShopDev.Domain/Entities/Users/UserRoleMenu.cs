using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System;

namespace ShopDev.Domain.Entities
{
    public class UserRoleMenu

    {
        [Required]
        public long RoleId
        {
            get; set;
        }
        [Required]
        public long MenuId
        {
            get; set;
        }

        public UserRole? UserRole
        {
            get; set;
        }
        public UserMenu? UserMenu
        {
            get; set;
        }
    }
}
