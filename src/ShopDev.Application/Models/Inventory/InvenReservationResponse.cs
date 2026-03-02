namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class InvenReservationResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("inventory_id")]
        public long InventoryId
        {
            get; set;
        }
        [JsonPropertyName("quantity")]
        public int Quantity
        {
            get; set;
        }
        [JsonPropertyName("cart_id")]
        public long CartId
        {
            get; set;
        }
        [JsonPropertyName("cart_item_id")]
        public long CartItemId
        {
            get; set;
        }

        [JsonPropertyName("create_at")]
        public DateTime CreateAt
        {
            get; set;
        }
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt
        {
            get; set;
        }
        [JsonPropertyName("expired_at")]
        public DateTime ExpiredAt
        {
            get; set;
        }
        [JsonPropertyName("is_active")]
        public bool IsActive
        {
            get; set;
        } = false;

        [JsonPropertyName("cart")]
        [DefaultValue(null)]
        public CartResponse? Cart
        {
            get; set;
        } = null;

        [JsonPropertyName("cart_item")]
        [DefaultValue(null)]
        public CartItemResponse? CartItem
        {
            get; set;
        } = null;

        [JsonPropertyName("inventory")]
        [DefaultValue(null)]
        public InventoryResponse? Inventory
        {
            get; set;
        } = null;
    }
}
