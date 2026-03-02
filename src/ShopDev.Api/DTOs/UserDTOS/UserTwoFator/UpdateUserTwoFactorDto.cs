namespace ShopDev.Api.DTOs
{

    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UpdateUserTwoFactorDto
    {
        [Required]
        [DefaultValue(1654654)]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [DefaultValue(null)]
        [JsonPropertyName("two_factor_auth_type")]
        public int? TwoFactorAuthType { get; set; } = null;
        [JsonPropertyName("two_factor_auth_secret")]
        [DefaultValue(null)]
        public string? TwoFactorAuthSecret
        {
            get; set;
        } = null;
        [JsonPropertyName("two_factor_phone")]
        [DefaultValue(null)]
        public string? TwoFactorPhone
        {
            get; set;
        } = null;
        [JsonPropertyName("two_factor_email")]
        [DefaultValue(null)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
           ErrorMessage = "Email không hợp lệ.")]
        public string? TwoFactorEmail
        {
            get; set;
        } = null;
        [Required]
        [JsonPropertyName("two_factor_is_active")]
        [DefaultValue(null)]
        public int? TwoFactorIsActive { get; set; } = null;
    }
}
