namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UpdateUserSessionDto
    {
        [JsonPropertyName("id")]
        [DefaultValue(0)]
        [Required]
        public long Id
        {
            get; set;
        }

        [JsonPropertyName("is_revoked")]
        public bool IsRevoked
        {
            get; set;
        }
        [JsonPropertyName("expire_at")]
        [DefaultValue(null)]
        public DateTime? ExpireAt { get; set; } = null;
        [JsonPropertyName("device_id")]
        [DefaultValue(null)]
        public string? DeviceId { get; set; } = null;
        [JsonPropertyName("jti")]
        [DefaultValue(null)]
        public string? Jti { get; set; } = null;
        [JsonPropertyName("ip_address")]
        [DefaultValue(null)]
        public string? IpAddress { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("refresh_token")]
        public string? RefreshToken
        {
            get; set;
        } = null;
    }
}
