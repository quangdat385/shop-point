namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UserVerifyRes
    {
        [DefaultValue(156465)]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [DefaultValue("123456")]
        [JsonPropertyName("verify_otp")]
        public string VerifyOtp { get; set; } = string.Empty;
        [DefaultValue("example@gmail.com")]
        [JsonPropertyName("verify_key")]
        public required string VerifyKey
        {
            get; set;
        }
        [DefaultValue("5e884898da28047151d0e56f8dc6292773603d0d6aabbdd62a11ef721d1542d8")]
        [JsonPropertyName("verify_key_hash")]
        public required string VerifyKeyHash
        {
            get; set;
        }
        [DefaultValue(1)]
        [JsonPropertyName("verify_type")]
        public int VerifyType
        {
            get; set;
        } = 1;
        [DefaultValue(0)]
        [JsonPropertyName("is_verified")]
        public required int IsVerified
        {
            get; set;
        }
        [DefaultValue(0)]
        [JsonPropertyName("is_deleted")]
        public int IsDeleted
        {
            get; set;
        } = 0;
    }
}
