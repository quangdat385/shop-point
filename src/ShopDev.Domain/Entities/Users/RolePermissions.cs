namespace ShopDev.Domain.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;

    public class RolePermission
    {
        [Required]
        public long RoleId
        {
            get; set;
        }

        [Required]
        public long PermissionId
        {
            get; set;
        }

        public long? ShopId
        {
            get; set;
        } // NULL = platform level, có giá trị = shop level

        public long GrantedBy
        {
            get; set;
        }
        public DateTime GrantedAt { get; set; }
        public DateTime? UpdatedAt { get; set;
        }

        // Navigation properties
        public UserRole Role { get; set; } = null!;
        public Permission Permission { get; set; } = null!;
        public Shop? Shop
        {
            get; set;
        }
    }
}
