namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public sealed class SkuAttrDto
    {
        [Required]
        [JsonPropertyName("sku_no")]
        public string SkuNo { get; set; } = string.Empty;

        [Required]
        [JsonPropertyName("sku_attrs")]
        public string SkuAttrs { get; set; } = "{}";
    }
}
