namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class OrderItemDto
    {
        [JsonPropertyName("product_id")]
        [Required]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("shop_id")]
        [Required]
        public long ShopId
        {
            get; set;
        }

        [JsonPropertyName("store_id")]
        [DefaultValue(null)]
        public long? StoreId
        {
            get; set;
        } = null;

        [JsonPropertyName("product_name")]
        [Required]
        public string ProductName { get; set; } = string.Empty;

        [JsonPropertyName("quantity")]
        [Required]
        public int Quantity
        {
            get; set;
        }

        [JsonPropertyName("unit_price")]
        [Required]
        public decimal UnitPrice
        {
            get; set;
        }

        [JsonPropertyName("line_total")]
        public decimal LineTotal
        {
            get; set;
        }
    }
}
