namespace ShopDev.Domain.Entities
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using ShopDev.Domain.Entities;
    public class Permission
    {

        public long Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string PermissionName { get; set; } = null!;
        [Required]
        [MaxLength(255)]
        public string PermissionCode { get; set; } = null!;
        [MaxLength(500)]
        public string? Description { get; set; }  = null!;
        [MaxLength(50)]
        public string? Category { get; set; }  = null!;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public List<RolePermission> RolePermissions { get; set; } = new();

    }
}
