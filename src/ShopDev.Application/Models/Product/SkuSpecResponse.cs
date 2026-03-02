namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class SkuSpecResponse
    {
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("sku_no")]
        public string SkuNo { get; set; } = string.Empty;
        [JsonPropertyName("spec_name")]
        public string SpecName { get; set; } = string.Empty;
        [JsonPropertyName("spec_value")]
        public string SpecValue { get; set; } = string.Empty;
        [JsonPropertyName("sort")]
        public int Sort
        {
            get; set;
        } = 0;
        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt { get; set; } = null;
        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt { get; set; } = null;
    }
}
