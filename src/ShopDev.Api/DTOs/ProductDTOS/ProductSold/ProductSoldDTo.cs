namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class ProductSoldDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }
        [JsonPropertyName("sold")]
        public int Sold
        {
            get; set;
        } = 0;
    }
}
