namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class ProductCategoryDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("category_id")]
        public long CategoryId
        {
            get; set;
        }
    }
}
