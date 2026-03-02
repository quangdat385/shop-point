namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class InvenReservationDto
    {
        [Required]
        [JsonPropertyName("inventory_id")]
        public long InventoryId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("quantity")]
        public int Quantity
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("cart_id")]
        public long CartId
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
    }
}
