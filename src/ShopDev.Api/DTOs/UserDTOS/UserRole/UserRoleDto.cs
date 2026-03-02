namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    public class UserRoleDto
    {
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
    }
}
