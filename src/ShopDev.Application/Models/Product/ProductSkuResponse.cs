namespace ShopDev.Application.Models
{
    using ShopDev.Application.Models;
    using System.Text.Json.Serialization;
    using System.ComponentModel;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class ProductSkuResponse
    {
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("sku_id")]
        public long SkuId
        {
            get; set;
        }

        [JsonPropertyName("sku")]
        public SkuResponse? Sku
        {
            get; set;
        }
        [JsonPropertyName("sd_product")]
        public SdProductResponse? SdProduct
        {
            get; set;
        }
    }
}
