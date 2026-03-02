namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public sealed class SdProductDto
    {
        [MaxLength(100)]
        [JsonPropertyName("spu_no")]
        [DefaultValue(null)]
        public string? SpuNo
        {
            get; set;
        } = null;

        [Required]
        [MaxLength(255)]
        [JsonPropertyName("product_name")]
        public string ProductName { get; set; } = string.Empty;

        [MaxLength(1000)]
        [JsonPropertyName("product_desc")]
        [DefaultValue(null)]
        public string? ProductDesc
        {
            get; set;
        }= null;
        [JsonPropertyName("product_status")]
        [DefaultValue(0)]
        public byte? ProductStatus
        {
            get; set;
        } = 0;

        [Required]
        [MaxLength(50)]
        [JsonPropertyName("product_type")]
        public string ProductType { get; set; } = string.Empty;
        [JsonPropertyName("product_attrs")]
        public string? ProductAttrs
        {
            get; set;
        }

        [MaxLength(20)]
        [JsonPropertyName("uom")]
        [DefaultValue(null)]
        public string? Uom
        {
            get; set;
        } = null;
        [JsonPropertyName("is_deleted")]
        public bool IsDeleted
        {
            get; set;
        } = false;
        [JsonPropertyName("sort")]
        public int Sort
        {
            get; set;
        } = 0;
        [DefaultValue(null)]
        [JsonPropertyName("product_medias")]
        public List<ProductMediaDto>? ProductMedias { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("product_categories")]
        public List<ProductCategoryDto>? ProductCategories { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("product_locations")]
        public List<ProductLocationDto>? ProductLocations { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("product_discounts")]
        public List<ProductDiscountDto>? ProductDiscounts { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("product_skus")]
        public List<ProductSkuDto>? ProductSkus { get; set; } = null;
    }
}
