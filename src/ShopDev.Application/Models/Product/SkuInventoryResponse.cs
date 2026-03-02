namespace ShopDev.Application.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class SkuInventoryResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("sku_no")]
        public string SkuNo { get; set; } = string.Empty;
        [JsonPropertyName("location_id")]
        public long LocationId
        {
            get; set;
        }
        [JsonPropertyName("stock")]
        public int Stock
        {
            get; set;
        } = 0;
        [JsonPropertyName("uom")]
        public string? Uom
        {
            get; set;
        }
        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        } = null;
        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        } = null;

    }
}
