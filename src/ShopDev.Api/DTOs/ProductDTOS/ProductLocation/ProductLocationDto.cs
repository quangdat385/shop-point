namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;


    public sealed class ProductLocationDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("location_id")]
        public long LocationId
        {
            get; set;
        }
    }
}
