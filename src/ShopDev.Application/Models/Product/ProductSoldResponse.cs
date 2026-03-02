namespace ShopDev.Application.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class ProductSoldResponse
    {
        [JsonPropertyName("id")]
        public long Id { get; set;
        }

        [JsonPropertyName("product_id")]
        public long ProductId { get; set; }
        [JsonPropertyName("sold")]
        public int Sold { get; set; }

        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt { get; set; } = null;

        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt { get; set; } = null;
    }
}
