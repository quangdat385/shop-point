namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateVerifyDto
    {
        [Required]
        [JsonPropertyName("id")]
        [DefaultValue(123456)]
        public long Id { get; set; }

        [Range(0, 1)]
        [DefaultValue(0)]
        [JsonPropertyName("is_verified")]
        public int IsVerified
        {
            get; set;
        }
    }
}
