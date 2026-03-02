namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UserInfoResponse
    {
        [DefaultValue(1234566)]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("user_account")]
        [DefaultValue("example_user_account")]
        public string UserAccount { get; set; } = string.Empty;
        [JsonPropertyName("user_nickname")]
        [DefaultValue("example_nickname")]
        public string? UserNickname { get; set; } = null;
        [JsonPropertyName("user_avatar")]
        public string? UserAvatar { get; set; } = null;
        [JsonPropertyName("user_state")]
        [DefaultValue(0)]
        public int UserState { get; set; } = 0;
        [JsonPropertyName("user_gender")]
        [DefaultValue(0)]
        public int UserGender { get; set; } = 0;
        [JsonPropertyName("user_mobile")]
        [DefaultValue("0123456789")]
        public string? UserMobile { get; set; } = null;
        [JsonPropertyName("user_birthday")]
        public DateTime? UserBirthday { get; set; } = null;
        [JsonPropertyName("user_email")]
        public string? UserEmail { get; set; } = null;
        [JsonPropertyName("user_is_authentication")]
        public bool UserIsAuthentication { get; set; } = false;
    }
}
