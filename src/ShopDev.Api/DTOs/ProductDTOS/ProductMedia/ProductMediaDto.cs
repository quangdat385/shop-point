namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public sealed class ProductMediaDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }
        [JsonPropertyName("media_type")]
        public string MediaType { get; set; } = "image";
        [JsonPropertyName("url")]
        [Required]
        public string Url { get; set; } = string.Empty;
        [JsonPropertyName("thumbnail_url")]
        [DefaultValue(null)]
        public string? ThumbnailUrl
        {
            get; set;
        } = null;
    }
}
