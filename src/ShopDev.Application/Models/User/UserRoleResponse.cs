namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UserRoleResponse
    {
        [Key]
        [JsonPropertyName("id")]
        [DefaultValue(123456789)]
        public long Id { get; set; }
        [JsonPropertyName("role_name")]
        [DefaultValue("Administrator")]
        public string RoleName { get; set; } = string.Empty;
        [JsonPropertyName("role_description")]
        [DefaultValue("Has full access to all system features.")]
        public string? RoleDescription { get; set; }
        [JsonPropertyName("user_created")]
        [DefaultValue(987654321)]
        public long UserCreated { get; set; }
        [JsonPropertyName("created_at")]
        [DefaultValue("2024-01-01T12:00:00Z")]
        public DateTime? CreatedAt { get; set; }
        [JsonPropertyName("updated_at")]
        [DefaultValue("2024-01-01T12:00:00Z")]
        public DateTime? UpdatedAt { get; set; }
        [JsonPropertyName("user_menus")]
        [DefaultValue(null)]
        public List<UserMenuResponse>? UserMenus { get; set; } = null;
    }
}
