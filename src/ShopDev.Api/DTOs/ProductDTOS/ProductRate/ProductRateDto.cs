namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class ProductRateDto
    {
        [JsonPropertyName("product_id")]
        [Required]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("user_id")]
        [Required]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("rating")]
        [Required]
        public int Rating
        {
            get; set;
        } = 1;
    }
}
