namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UserSessionResponse
    {
        [DefaultValue(1234566)]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("user_id")]
        [DefaultValue(1234566)]
        public long UserId
        {
            get; set;
        }
        [JsonPropertyName("device_id")]
        [DefaultValue("example_device_id")]
        public string DeviceId
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("refresh_token")]
        [DefaultValue("example_refresh_token")]
        public string RefreshToken
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("jti")]
        [DefaultValue("example_jti")]
        public string Jti
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("ip_address")]
        [DefaultValue("127.0.0.1")]
        public string? IpAddress
        {
            get; set;
        }
        [JsonPropertyName("is_revoked")]
        [DefaultValue(false)]
        public bool IsRevoked
        {
            get; set;
        }
        [JsonPropertyName("expire_at")]
        public DateTime ExpireAt { get; set; }
    }
}
