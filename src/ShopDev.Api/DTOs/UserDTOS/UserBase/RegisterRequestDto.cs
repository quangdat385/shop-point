namespace ShopDev.Api.DTOs
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class ResisterRequestDto
    {
        [Required]
        [DefaultValue("abcxyz@gmail.com")]
        [JsonPropertyName("user_verify_key")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
           ErrorMessage = "Email không hợp lệ.")]
        public string UserVerifyKey { get; set; } = string.Empty;
        [Required]
        [DefaultValue("TEST_USER")]
        [JsonPropertyName("user_purpose")]
        public string UserPurpose { get; set;} = "TEST_USER";
    }
}
