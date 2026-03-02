namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class CartResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("items")]
        public List<CartItemResponse> Items
        {
            get; set;
        } = new();

        [JsonPropertyName("total_quantity")]
        public int TotalQuantity
        {
            get; set;
        }

        [JsonPropertyName("total_amount")]
        public decimal TotalAmount
        {
            get; set;
        }

        [JsonPropertyName("is_checked_out")]
        public bool IsCheckedOut { get; set; } = false;

        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt { get; set; } = null;

        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        }

        [JsonPropertyName("user_base")]
        public UserBaseResponse UserBase { get; set; } = new UserBaseResponse();
    }
}
