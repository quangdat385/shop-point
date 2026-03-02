namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class SkuInventoryDto
    {
        [Required]
        [JsonPropertyName("sku_no")]
        public string SkuNo { get; set; } = string.Empty;
        [Required]
        [JsonPropertyName("location_id")]
        public long LocationId
        {
            get; set;
        }
        [Required]
        [JsonPropertyName("stock")]
        public int Stock
        {
            get; set;
        } = 0;

        [MaxLength(20)]
        [JsonPropertyName("uom")]
        public string? Uom
        {
            get; set;
        }
    }
}
