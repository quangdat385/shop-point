namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UserSessionDto
    {


        [Required]
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [Required]
        [MaxLength(100)]
        [JsonPropertyName("device_id")]
        public string DeviceId
        {
            get; set;
        } = string.Empty;

        [Required]
        [MaxLength(255)]
        [JsonPropertyName("refresh_token")]
        public string RefreshToken
        {
            get; set;
        } = string.Empty;

        [MaxLength(255)]
        [JsonPropertyName("jti")]
        public string Jti
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("ip_address")]
        public string? IpAddress
        {
            get; set;
        }

        [JsonPropertyName("is_revoked")]
        public bool IsRevoked
        {
            get; set;
        }
        [JsonPropertyName("expire_at")]
        public DateTime ExpireAt
        {
            get; set;
        }
    }
}
