namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class BrandDto
    {
        
        [JsonPropertyName("name")]
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("description")]
        [MaxLength(500)]
        [DefaultValue(null)]
        public string? Description { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("logoUrl")]
        public string? LogoUrl
        {
            get; set;
        } = null;
    }
}
