namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using System.ComponentModel.DataAnnotations;
    public class OrderDto
    {
        [JsonPropertyName("order_number")]
        [Required]
        public string OrderNumber { get; set; } = string.Empty;

        [JsonPropertyName("user_id")]
        [Required]
        public long UserId { get; set; }

        [JsonPropertyName("cart_id")]
        [Required]
        public long CartId
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("sub_total")]
        public decimal SubTotal
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("tax_amount")]
        public decimal TaxAmount
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("discount_amount")]
        public decimal DiscountAmount
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("total_amount")]
        public decimal TotalAmount
        {
            get; set;
        }

        [JsonPropertyName("status")]
        [DefaultValue("Pending")]
        public string Status
        {
            get; set;
        } = "Pending";

        [JsonPropertyName("notes")]
        [DefaultValue(null)]
        public string? Notes
        {
            get; set;
        } = null;
    }
}
