namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UpdateUserVerifyDto
    {
        [Required]
        [JsonPropertyName("id")]
        [DefaultValue(123456)]
        public long Id { get; set; }

        [StringLength(6, MinimumLength = 6)]
        [DefaultValue(null)]
        [JsonPropertyName("verify_otp")]
        public string? VerifyOtp { get; set; } = null;

        [EmailAddress]
        [JsonPropertyName("verify_key")]
        [DefaultValue(null)]
        public string? VerifyKey { get; set; } = null;

        [Range(1, 10)]
        [JsonPropertyName("verify_type")]
        [DefaultValue(null)]
        public int? VerifyType { get; set; } = null;
    }
}
