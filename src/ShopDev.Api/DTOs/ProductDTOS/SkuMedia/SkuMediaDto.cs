namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class SkuMediaDto
    {
        [Required]
        [JsonPropertyName("sku_no")]
        public string SkuNo { get; set; } = string.Empty;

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
