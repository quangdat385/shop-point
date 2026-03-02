namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public sealed class SkuDto
    {
        [Required]
        [JsonPropertyName("sku_no")]
        public string SkuNo { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [JsonPropertyName("sku_name")]
        public string SkuName { get; set; } = string.Empty;

        [MaxLength(500)]
        [JsonPropertyName("sku_description")]
        public string? SkuDescription
        {
            get; set;
        }
        [JsonPropertyName("sku_type")]
        public byte? SkuType
        {
            get; set;
        }
        [JsonPropertyName("status")]
        public byte Status
        {
            get; set;
        } = 0;

        [MaxLength(20)]
        [JsonPropertyName("uom")]
        public string? Uom
        {
            get; set;
        }
        [JsonPropertyName("sort")]
        public int Sort
        {
            get; set;
        } = 0;
        [JsonPropertyName("sku_price")]
        public decimal SkuPrice
        {
            get; set;
        }
        [JsonPropertyName("sku_specs")]
        public List<SkuSpecDto> SkuSpecs { get; set; } = new();
        [JsonPropertyName("sku_attr")]
        public SkuAttrDto SkuAttr
        {
            get; set;
        } = new();
        [JsonPropertyName("sku_medias")]
        public List<SkuMediaDto>? SkuMedias { get; set; } = new();
        [JsonPropertyName("sku_inventories")]
        public List<SkuInventoryDto>? SkuInventories { get; set; } = new();
    }
}
