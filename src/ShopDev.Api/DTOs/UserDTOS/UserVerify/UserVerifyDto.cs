namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class UserVerifyDto
    {
        [StringLength(6, MinimumLength = 6)]
        [DefaultValue(null)]
        [JsonPropertyName("verify_otp")]
        public string? VerifyOtp { get; set; } = null;
        [Required]
        [EmailAddress]
        [DefaultValue("example@gmail.com")]
        [JsonPropertyName("verify_key")]
        public string VerifyKey { get; set; } = string.Empty;
        [DefaultValue(null)]
        [JsonPropertyName("verify_key_hash")]
        public string? VerifyKeyHash { get; set; } = null;
        [Range(1, 10)]
        [DefaultValue(1)]
        [JsonPropertyName("verify_type")]
        public int VerifyType
        {
            get; set;
        } = 1;
        [Range(0, 1)]
        [DefaultValue(0)]
        [JsonPropertyName("is_verified")]
        public int IsVerified
        {
            get; set;
        } = 0;
        [Range(0, 1)]
        [DefaultValue(0)]
        [JsonPropertyName("is_deleted")]
        public int IsDeleted
        {
            get; set;
        } = 0;
        [DefaultValue(null)]
        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt
        {
            get; set;
        } = null;
        [DefaultValue(null)]
        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt
        {
            get; set;
        } = null;
    }
}
