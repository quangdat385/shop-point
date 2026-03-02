namespace ShopDev.Application.Models
{

    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class ProductCategoryResponse
    {
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("category_id")]
        public long CategoryId
        {
            get; set;
        }

        [JsonPropertyName("category")]
        [DefaultValue(null)]
        public CategoryResponse? Category
        {
            get; set;
        }
        [JsonPropertyName("sd_product")]
        [DefaultValue(null)]
        public SdProductResponse? SdProduct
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
    }
}
