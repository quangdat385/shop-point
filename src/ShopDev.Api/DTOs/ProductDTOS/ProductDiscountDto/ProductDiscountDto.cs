namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class ProductDiscountDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("discount_id")]
        public long DiscountId
        {
            get; set;
        }
    }
}
