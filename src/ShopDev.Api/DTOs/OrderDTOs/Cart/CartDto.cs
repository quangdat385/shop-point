namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    using Microsoft.EntityFrameworkCore;
    public class CartDto
    {
        
        [JsonPropertyName("user_id")]
        [Required]
        public long UserId { get; set; }

        [Required]
        [JsonPropertyName("items")]
        public List<CartItemDto> Items { get; set; } = new();

        [Required]
        [JsonPropertyName("total_quantity")]
        public int TotalQuantity { get; set; }

        [Required]
        [JsonPropertyName("total_amount")]
        public decimal TotalAmount { get; set; }

        [JsonPropertyName("is_checked_out")]
        public bool IsCheckedOut { get; set; } = false;
    }
}
