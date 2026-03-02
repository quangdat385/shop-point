namespace ShopDev.Api.DTOs.ProductDTOS
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public sealed class UpdateProductMediaDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [DefaultValue(null)]
        [JsonPropertyName("product_id")]
        public long? ProductId
        {
            get; set;
        } = null;
        [DefaultValue(null)]
        [JsonPropertyName("media_type")]
        public string? MediaType { get; set; } = null;

        [JsonPropertyName("url")]
        [DefaultValue(null)]
        public string? Url { get; set; } = null;

        [JsonPropertyName("thumbnail_url")]
        [DefaultValue(null)]
        public string? ThumbnailUrl
        {
            get; set;
        } = null;
    }
}
