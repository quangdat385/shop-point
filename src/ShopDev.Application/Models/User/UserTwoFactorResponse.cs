namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UserTwoFactorResponse
    {
        
        [JsonPropertyName("id")]
        [DefaultValue(12345655)]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("user_id")]
        [DefaultValue(987654321)]
        public long UserId
        {
            get; set;
        }
        [JsonPropertyName("two_factor_auth_type")]
        [DefaultValue(0)]
        public int TwoFactorAuthType { get; set; }
        [JsonPropertyName("two_factor_auth_secret")]
        [DefaultValue("secret")]
        public string? TwoFactorAuthSecret
        {
            get; set;
        }
        [JsonPropertyName("two_factor_phone")]
        [DefaultValue("+1234567890")]
        public string? TwoFactorPhone
        {
            get; set;
        }= null;
        [JsonPropertyName("two_factor_email")]
        [DefaultValue("example@gmail.com")]
        public string? TwoFactorEmail
        {
            get; set;
        }
        [JsonPropertyName("two_factor_is_active")]
        [DefaultValue(0)]
        public int TwoFactorIsActive { get; set; } = 0;
        [JsonPropertyName("created_at")]
        [DefaultValue("2023-01-01T00:00:00Z")]
        public DateTime? CreatedAt
        {
            get; set;
        }
        [JsonPropertyName("updated_at")]
        [DefaultValue("2023-01-01T00:00:00Z")]
        public DateTime? UpdatedAt
        {
            get; set;
        }
    }

}
