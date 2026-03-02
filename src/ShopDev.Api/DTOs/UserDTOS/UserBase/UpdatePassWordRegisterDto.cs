namespace ShopDev.Api.DTOs
{
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class UpdatePassWordRegisterDto
    {
        [Required]
        [DefaultValue("your token")]
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;
        [Required]
        [DefaultValue("12345678Aa@")]
        [JsonPropertyName("password")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
         ErrorMessage = "Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt.")]
        public string Password { get; set; } = string.Empty;
        [Required]
        [DefaultValue("12345678Aa@")]
        [JsonPropertyName("confirm_password")]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp với mật khẩu.")]
        public string ConfirmPassword { get; set; } = string.Empty;

    }
}
