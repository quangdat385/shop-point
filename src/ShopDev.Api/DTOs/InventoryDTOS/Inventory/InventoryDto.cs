namespace ShopDev.Api.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class InventoryDto
    {
        [Required]
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("sku_id")]
        public long SkuId
        {
            get; set;
        }

        [Required]
        [JsonPropertyName("shop_id")]
        public long ShopId
        {
            get; set;
        }
        [DefaultValue(null)]
        [JsonPropertyName("store_id")]
        public long? StoreId
        {
            get; set;
        } = null;

        [JsonPropertyName("user_created")]
        [Required]
        public long UserCreated
        {
            get; set;
        }

        [JsonPropertyName("inven_stock")]
        public int InvenStock
        {
            get; set;
        } = 0;
    }
}
