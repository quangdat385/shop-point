namespace ShopDev.Application.Models
{

    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class ProductMediaResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("media_type")]
        public string MediaType { get; set; } = "image";

        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        [JsonPropertyName("thumbnail_url")]
        [DefaultValue(null)]
        public string? ThumbnailUrl
        {
            get; set;
        }

        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        }

        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        }
    }
}
