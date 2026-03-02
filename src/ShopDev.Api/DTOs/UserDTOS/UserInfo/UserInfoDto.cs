namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UserInfoDto
    {
        [Required]
        [DefaultValue("abcxyz@gmail.com")]
        [JsonPropertyName("user_account")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                           @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
            ErrorMessage = "Email không hợp lệ.")]
        public string UserAccount { get; set; } = string.Empty;

        [DefaultValue(null)]
        [MaxLength(255)]
        [JsonPropertyName("user_nickname")]
        public string? UserNickname
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [Url]
        [JsonPropertyName("user_avatar")]
        public string? UserAvatar
        {
            get; set;
        } = null;

        [DefaultValue(0)]
        [JsonPropertyName("user_state")]
        public int UserState
        {
            get; set;
        } = 0;

        [DefaultValue(0)]
        [JsonPropertyName("user_gender")]
        public int UserGender
        {
            get; set;
        } = 0;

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
        } = null;

        [EmailAddress]
        [JsonPropertyName("user_email")]
        [MaxLength(255)]
        [DefaultValue(null)]
        public string? UserEmail
        {
            get; set;
        } = null;

        [JsonPropertyName("user_is_authentication")]
        [DefaultValue(false)]
        public bool UserIsAuthentication
        {
            get; set;
        }= false;
    }
}
