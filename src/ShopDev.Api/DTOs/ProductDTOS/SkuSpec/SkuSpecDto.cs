namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class SkuSpecDto
    {
        [Required]
        [MaxLength(100)]
        [JsonPropertyName("spec_name")]
        public string SpecName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [JsonPropertyName("spec_value")]
        public string SpecValue { get; set; } = string.Empty;

        [JsonPropertyName("sort")]
        public int Sort
        {
            get; set;
        } = 0;
    }
}
