namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class BrandUpdateDto
    {

        [JsonPropertyName("name")]
        [DefaultValue(null)]
        [MaxLength(100)]
        public string? Name { get; set; } =  null;

        [JsonPropertyName("description")]
        [MaxLength(500)]
        [DefaultValue(null)]
        public string? Description { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("logoUrl")]
        public string? LogoUrl
        {
            get; set;
        } = null;
    }
}
