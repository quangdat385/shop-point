namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class CartItemResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("cart_id")]
        public long CartId
        {
            get; set;
        }

        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("shop_id")]
        public long ShopId
        {
            get; set;
        }

        [JsonPropertyName("sku_id")]
        public long SkuId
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
        public string ProductName { get; set; } = string.Empty;

        [JsonPropertyName("quantity")]
        public int Quantity
        {
            get; set;
        }
        [JsonPropertyName("unit_price")]
        public decimal UnitPrice
        {
            get; set;
        }
        [JsonPropertyName("line_total")]
        public decimal LineTotal => Quantity * UnitPrice;

        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        } = null;

        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        } = null;
        [JsonPropertyName("sku")]
        public SkuResponse Sku { get; set; } = new();
    }
}
