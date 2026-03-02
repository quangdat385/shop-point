namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class InventoryResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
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
        [JsonPropertyName("shop_id")]
        public long ShopId
        {
            get; set;
        }
        [JsonPropertyName("store_id")]
        public long? StoreId
        {
            get; set;
        }
        [JsonPropertyName("user_created")]
        public long UserCreated
        {
            get; set;
        }
        [JsonPropertyName("inven_stock")]
        public int InvenStock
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
        [JsonPropertyName("inventory_reservations")]
        public List<InvenReservationResponse> InvenReservations { get; set; } = new();

        [JsonPropertyName("product")]
        [DefaultValue(null)]
        public SdProductResponse? Product { get; set; } = null;

        [JsonPropertyName("sku")]
        [DefaultValue(null)]
        public SkuResponse? Sku { get; set; } = null;

        [JsonPropertyName("store")]
        [DefaultValue(null)]
        public StoreResponse? Store { get; set; } = null;

        [JsonPropertyName("shop")]
        [DefaultValue(null)]
        public ShopResponse? Shop { get; set; } = null;

        [JsonPropertyName("user")]
        [DefaultValue(null)]
        public UserBaseResponse? UserBase { get; set; } = null;
    }
}
