namespace ShopDev.Api.DTOs
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    public class UpdateUserBaseDto
    {
        [Required]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [Required]
        [DefaultValue("abcxyz@gmail.com")]
        [JsonPropertyName("user_account")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                           @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
            ErrorMessage = "Email không hợp lệ.")]
        public string? UserAccount
        {
            get; set;
        }

        [JsonPropertyName("password")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
         ErrorMessage = "Password must be at least 8 characters, include upper and lower case letters, a number, and a special character.")]
        public string? Password
        {
            get; set;
        }

        [Range(0, 1)]
        [JsonPropertyName("is_two_factor_enabled")]
        public int? IsTwoFactorEnabled
        {
            get; set;
        }
    }
}
