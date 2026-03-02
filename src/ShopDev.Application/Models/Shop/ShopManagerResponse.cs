namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;

    public class ShopManagerResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("userId")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("shopId")]
        public long ShopId
        {
            get; set;
        }

        [JsonPropertyName("storeId")]
        [DefaultValue(null)]
        public long? StoreId
        {
            get; set;
        } = null;
        [JsonPropertyName("userBase")]
        public UserBaseResponse UserBase
        {
            get; set;
        } = new();
        
        [JsonPropertyName("shop")]
        public ShopResponse Shop
        {
            get; set;
        } = new();
        [JsonPropertyName("store")]
        [DefaultValue(null)]
        public StoreResponse? Store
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
    }
}
