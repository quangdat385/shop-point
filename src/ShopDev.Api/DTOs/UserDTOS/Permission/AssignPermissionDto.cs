namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;
    public class AssignPermissionDto
    {
        [Required]
        [JsonPropertyName("roleId")]
        public long RoleId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("permissionId")]
        public long PermissionId
        {
            get; set;
        }
    }
}
