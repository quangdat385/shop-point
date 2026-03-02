namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using System.Collections.Generic;

    public class StoreResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("storeName")]
        public string StoreName
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("shopId")]
        public long ShopId
        {
            get; set;
        }

        [JsonPropertyName("createdAt")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        } = null;

        [JsonPropertyName("updatedAt")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        } = null;

        [JsonPropertyName("storeManagers")]
        public List<ShopManagerResponse> StoreManagers
        {
            get; set;
        } = new();

        [JsonPropertyName("inventories")]
        [DefaultValue(null)]
        public List<InventoryResponse>? Inventories
        {
            get; set;
        } = null;

        [JsonPropertyName("shop")]
        public ShopResponse Shop
        {
            get; set;
        } = new ShopResponse();
    }
}
