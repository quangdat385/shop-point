namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UserTwoFactorDto
    {
        [Required]
        [DefaultValue(12345655)]
        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }
        [DefaultValue(0)]
        [JsonPropertyName("two_factor_auth_type")]
        public int TwoFactorAuthType { get; set; } = 0;
        [JsonPropertyName("two_factor_auth_secret")]
        [DefaultValue("secret")]
        public string? TwoFactorAuthSecret
        {
            get; set;
        } = null;
        [JsonPropertyName("two_factor_phone")]
        [DefaultValue("+1234567890")]
        public string? TwoFactorPhone
        {
            get; set;
        } = null;
        [JsonPropertyName("two_factor_email")]
        [DefaultValue("example@gmail.com")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
           ErrorMessage = "Email không hợp lệ.")]
        public string? TwoFactorEmail
        {
            get; set;
        } = null;
        [JsonPropertyName("two_factor_is_active")]
        [DefaultValue(0)]
        public int TwoFactorIsActive { get; set; } = 0;
    }
}
