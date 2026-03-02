namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class CustomerDto
    {
        [Required]
        [JsonPropertyName("first_name")]
        [DefaultValue("Đạt")]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        [DefaultValue("Nguyễn")]
        [JsonPropertyName("last_name")]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [JsonPropertyName("phone_number")]
        [DefaultValue("0123456789")]
        [Phone]
        [MaxLength(15)]
        public string PhoneNumber
        {
            get; set;
        }= string.Empty;
        [DefaultValue(null)]
        [JsonPropertyName("email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                              @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
               ErrorMessage = "Email không hợp lệ.")]
        [MaxLength(255)]
        public string? Email
        {
            get; set;
        } = null;
        [Required]
        [JsonPropertyName("address")]
        [DefaultValue("123 Đường ABC, Phường XYZ, Quận 1,Tp.HCM")]
        public string Address { get; set; } = string.Empty;
        [JsonPropertyName("user_id")]
        [DefaultValue(null)]
        public long? UserId
        {
            get; set;
        }
    }
}
