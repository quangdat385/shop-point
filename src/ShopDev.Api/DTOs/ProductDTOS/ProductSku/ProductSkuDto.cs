namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class ProductSkuDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("sku_id")]
        public long SkuId
        {
            get; set;
        }
    }
}
