namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UpdateUserRoleDto
    {
        [Required]
        [JsonPropertyName("id")]
        [DefaultValue(10000)]
        public long Id { get; set;
        }
        [JsonPropertyName("role_name")]
        [DefaultValue("administrator")]
        public string? RoleName { get; set; }
        
        [JsonPropertyName("role_description")]
        [DefaultValue("Administrator with full permissions")]
        public string? RoleDescription { get; set; }
    }
}
