namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateSkuDto
    {
        [Required]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("sku_name")]
        [DefaultValue(null)]
        [MaxLength(100)]
        public string? SkuName { get; set; } = null;

        [JsonPropertyName("sku_description")]
        [DefaultValue(null)]
        [MaxLength(500)]
        public string? SkuDescription
        {
            get; set;
        } = null;

        [JsonPropertyName("sku_type")]
        [DefaultValue(null)]
        public byte? SkuType
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("status")]
        public byte Status
        {
            get; set;
        } = 0;

        [DefaultValue(null)]
        [JsonPropertyName("uom")]
        [MaxLength(20)]
        public string? Uom
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("sort")]
        public int? Sort
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("sku_price")]
        public decimal? SkuPrice
        {
            get; set;
        } = null;

        [JsonPropertyName("sku_specs")]
        public SkuSpecDto SkuSpecs { get; set; } = new();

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
