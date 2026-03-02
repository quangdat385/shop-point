namespace ShopDev.Api.DTOs
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class ForgotPasswordRequestDto
    {
        [Required]
        [DefaultValue("abcxyz@gmail.com")]
        [JsonPropertyName("email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                           @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
            ErrorMessage = "Email không hợp lệ.")]
        public required string Email { get; set; }
        [Required]
        [DefaultValue("TEST_USER")]
        [JsonPropertyName("purpose")]
        public required string Purpose { get; set; }
    }
}
