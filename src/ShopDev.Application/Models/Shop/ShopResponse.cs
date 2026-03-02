namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using System.Collections.Generic;
    using ShopDev.Domain.Entities;

    public class ShopResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("shopName")]
        public string ShopName
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("ownerId")]
        public long OwnerId
        {
            get; set;
        }
        [JsonPropertyName("inventoryId")]
        [DefaultValue(null)]
        public long? InventoryId 
        {
            get; set;
        } = null;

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

        [JsonPropertyName("stores")]
        public List<StoreResponse> Stores
        {
            get; set;
        } = new();

        [JsonPropertyName("shopManagers")]
        public List<ShopManagerResponse> ShopManagers
        {
            get; set;
        } = new();
        [JsonPropertyName("owner")]
        public UserBaseResponse Owner
        {
            get; set;
        } = new UserBaseResponse();
        [JsonPropertyName("products")]
        public List<SdProductResponse> Products
        {
            get; set;
        } = new();

        [JsonPropertyName("inventories")]
        [DefaultValue(null)]
        public List<InventoryResponse>? Inventories 
        {
            get; set;
        } = null;
    }
}
