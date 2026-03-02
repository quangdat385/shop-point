namespace ShopDev.Application.Models
{


    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;

    public class SdProductResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("spu_no")]
        public string? SpuNo
        {
            get; set;
        }

        [JsonPropertyName("product_name")]
        public string ProductName { get; set; } = string.Empty;

        [JsonPropertyName("product_desc")]
        [DefaultValue(null)]
        public string? ProductDesc
        {
            get; set;
        }

        [JsonPropertyName("product_status")]
        [DefaultValue(null)]
        public byte? ProductStatus
        {
            get; set;
        }

        [JsonPropertyName("product_type")]
        public string ProductType { get; set; } = string.Empty;

        [JsonPropertyName("product_attrs")]
        [DefaultValue(null)]
        public object ProductAttrs
        {
            get; set;
        } = new
        {
        };

        [JsonPropertyName("uom")]
        [DefaultValue(null)]
        public string? Uom
        {
            get; set;
        }

        [JsonPropertyName("is_deleted")]
        [DefaultValue(null)]
        public bool? IsDeleted
        {
            get; set;
        } = null;

        [JsonPropertyName("sort")]
        public int Sort
        {
            get; set;
        }

        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        }

        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        }

        [JsonPropertyName("medias")]
        public List<ProductMediaResponse> ProductMedias { get; set; } = new();

        [JsonPropertyName("categories")]
        public List<ProductCategoryResponse> ProductCategories { get; set; } = new();

        [JsonPropertyName("locations")]
        public List<ProductLocationResponse> ProductLocations { get; set; } = new();

        [JsonPropertyName("discounts")]
        public List<ProductDiscountResponse> ProductDiscounts { get; set; } = new();

        [JsonPropertyName("skus")]
        public List<ProductSkuResponse> ProductSkus { get; set; } = new();

        [JsonPropertyName("shop_id")]
        public long ShopId
        {
            get; set;
        }

        [JsonPropertyName("brand")]
        [DefaultValue(null)]
        public BrandResponse? Brand { get; set; } = null;

        [JsonPropertyName("sold")]
        public ProductSoldResponse? ProductSold { get; set;} = null;

        [JsonPropertyName("likes_count")]
        public int LikesCount { get; set; }

        [JsonPropertyName("comments")]
        public List<ProductCommentResponse> ProductComments { get; set; } = new();

        [JsonPropertyName("rates")]
        public List<ProductRateResponse> ProductRates { get; set; } = new();

        [JsonPropertyName("inventories")]
        [DefaultValue(null)]
        public List<InventoryResponse>? Inventories { get; set; } = null;
    }
}

