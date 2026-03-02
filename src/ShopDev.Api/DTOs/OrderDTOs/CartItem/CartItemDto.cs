namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    public class CartItemDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("shop_id")]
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
        [Required]
        [JsonPropertyName("product_name")]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [JsonPropertyName("quantity")]
        public int Quantity
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("unit_price")]
        public decimal UnitPrice
        {
            get; set;
        }
        [JsonPropertyName("line_total")]
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
