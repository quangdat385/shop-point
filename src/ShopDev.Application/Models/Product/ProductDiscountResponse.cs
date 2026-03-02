namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class ProductDiscountResponse
    {
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("discount_id")]
        public long DiscountId
        {
            get; set;
        }

        [JsonPropertyName("discount")]
        [DefaultValue(null)]
        public DiscountResponse? Discount
        {
            get; set;
        }
        [JsonPropertyName("sd_product")]
        [DefaultValue(null)]
        public SdProductResponse? SdProduct
        {
            get; set;
        }
    }
}
