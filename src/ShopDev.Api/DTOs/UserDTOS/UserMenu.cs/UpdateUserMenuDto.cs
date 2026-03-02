namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UpdateUserMenuDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [MaxLength(255)]
        [JsonPropertyName("menu_name")]
        [DefaultValue(null)]
        public string? MenuName { get; set; } = null;
        [DefaultValue(null)]
        [MaxLength(255)]
        [JsonPropertyName("menu_pid")]
        public string? MenuPid
        {
            get; set;
        }  = null;
        [Required]
        [MaxLength(255)]
        [JsonPropertyName("menu_prefix")] 
        public string? MenuPrefix { get; set; } = null;
        [Required]
        [MaxLength(255)]
        [JsonPropertyName("menu_url")]
        public string? MenuUrl { get; set; } = null;
        [Required]
        [MaxLength(255)]
        [JsonPropertyName("user_created")]
        public long? UserCreated { get; set; } = 0;
    }
}
