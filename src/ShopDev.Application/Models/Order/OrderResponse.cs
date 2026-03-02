namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class OrderResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("order_id")]
        public string OrderNumber { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("cart_id")]
        public long CartId
        {
            get; set;
        }

        [JsonPropertyName("sub_total")]
        public decimal SubTotal
        {
            get; set;
        }

        [JsonPropertyName("tax_amount")]
        public decimal TaxAmount
        {
            get; set;
        }

        [JsonPropertyName("discount_amount")]
        public decimal DiscountAmount
        {
            get; set;
        }

        [JsonPropertyName("total_amount")]
        public decimal TotalAmount
        {
            get; set;
        }

        [JsonPropertyName("status")]
        public string Status
        {
            get; set;
        } = "Pending";

        [JsonPropertyName("notes")]
        public string? Notes
        {
            get; set;
        }

        [JsonPropertyName("placed_at")]
        public DateTime PlacedAt
        {
            get; set;
        }

        [JsonPropertyName("updated_at")] 
        public DateTime UpdatedAt
        {
            get; set;
        }

        [JsonPropertyName("items")]
        public List<OrderItemResponse> Items { get; set; } = new();

        [JsonPropertyName("user_base")]
        public UserBaseResponse UserBase { get; set; } = new();

        [JsonPropertyName("cart")]
        public CartResponse Cart { get; set; } = new();
    }
}
