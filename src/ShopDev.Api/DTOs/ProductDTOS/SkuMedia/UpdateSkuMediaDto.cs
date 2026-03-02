namespace ShopDev.Api.DTOs
{   using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateSkuMediaDto
    {
        [JsonPropertyName("media_type")]
        [DefaultValue(null)]
        public string? MediaType { get; set; } = null;

        [JsonPropertyName("url")]
        [DefaultValue(null)]
        public string? Url { get; set; } = null;
        [JsonPropertyName("thumbnail_url")]
        [DefaultValue(null)]
        public string? ThumbnailUrl { get; set; } = null;
    }
}
