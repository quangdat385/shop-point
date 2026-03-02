namespace ShopDev.Application.Models
{

    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class SkuAttrResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("sku_no")]
        public string SkuNo { get; set; } = string.Empty;

        [JsonPropertyName("attrs")]
        public object SkuAttrs
        {
            get; set;
        } = "{}";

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
