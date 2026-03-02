namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateUserInfoDto
    {
        [Required]
        [JsonPropertyName("id")]
        [DefaultValue(123456)]
        public long Id { get; set; }

        [EmailAddress]
        [JsonPropertyName("user_account")]
        [DefaultValue(null)]
        public string? UserAccount { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("user_nickname")]
        public string? UserNickname { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("user_avatar")]
        public string? UserAvatar
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("user_state")]
        public int? UserState
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("user_gender")]
        public int? UserGender
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [Phone]
        [MaxLength(20)]
        [JsonPropertyName("user_mobile")]
        public string? UserMobile
        {
            get; set;
        }= null;

        [DefaultValue(null)]
        [JsonPropertyName("user_birthday")]
        public DateTime? UserBirthday
        {
            get; set;
        }= null;

        [EmailAddress]
        [JsonPropertyName("user_email")]
        [MaxLength(255)]
        [DefaultValue(null)]
        public string? UserEmail
        {
            get; set;
        }= null;

        [JsonPropertyName("user_is_authentication")]
        [Required]
        public bool UserIsAuthentication
        {
            get; set;
        }
    }
}
