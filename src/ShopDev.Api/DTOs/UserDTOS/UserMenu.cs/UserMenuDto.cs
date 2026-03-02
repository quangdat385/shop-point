namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UserMenuDto
    {
        [Required]
        [MaxLength(255)]
        [DefaultValue("Dashboard")]
        [JsonPropertyName("menu_name")]
        public string MenuName { get; set; } = string.Empty;
        [Required]
        [MaxLength(255)]
        [DefaultValue("0")]
        [JsonPropertyName("menu_pid")]
        public string MenuPid { get; set; } = string.Empty;
        [Required]
        [MaxLength(255)]
        [DefaultValue("dashboard")]
        [JsonPropertyName("menu_prefix")]
        public string MenuPrefix { get; set; } = string.Empty;
        [Required]
        [MaxLength(255)]
        [Url]
        [DefaultValue("/dashboard")]
        [JsonPropertyName("menu_url")]
        public string MenuUrl { get; set; } = string.Empty;
        [Required]
        [DefaultValue(1000000)]
        [JsonPropertyName("user_created")]
        public long UserCreated { get; set; }
    }
}
