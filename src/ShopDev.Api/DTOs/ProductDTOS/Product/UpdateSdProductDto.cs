namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public sealed class UpdateSdProductDto
    {
        [Required]
        public long Id { get; set; }

        [MaxLength(100)]
        [JsonPropertyName("spu_no")]
        [DefaultValue(null)]
        public string? SpuNo
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [MaxLength(255)]
        [JsonPropertyName("product_name")]
        public string? ProductName { get; set; } = null!;

        [MaxLength(1000)]
        [JsonPropertyName("product_desc")]
        [DefaultValue(null)]
        public string? ProductDesc
        {
            get; set;
        }= null;

        [DefaultValue(null)]
        [MaxLength(50)]
        [JsonPropertyName("product_type")]
        public string? ProductType { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("product_attrs")]
        public string? ProductAttrs
        {
            get; set;
        } = null;
        [MaxLength(20)]
        [JsonPropertyName("uom")]
        [DefaultValue(null)]
        public string? Uom
        {
            get; set;
        } = null;
        [JsonPropertyName("sort")]
        [DefaultValue(null)]
        public int? Sort { get; set; } = null;
    }
}
