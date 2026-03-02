namespace ShopDev.Api.DTOs
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class VerifyOtpRequestDto
    {
        [Required]
        [DefaultValue("123456")]
        [JsonPropertyName("verify_otp")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Mã OTP phải gồm 6 chữ số.")]
        public string VerifyOtp { get; set; } = string.Empty;
        [Required]
        [DefaultValue("abcxyz@gmail.com")]
        [JsonPropertyName("verify_key")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                         @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
          ErrorMessage = "Email không hợp lệ.")]
        public string VerifyKey { get; set; } = string.Empty;
    }
}
