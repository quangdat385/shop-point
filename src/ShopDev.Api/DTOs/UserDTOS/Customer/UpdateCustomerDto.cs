namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateCustomerDto
    {
        [JsonPropertyName("id")]
        [Required]
        [DefaultValue(99999999)]
        public long Id { get; set; }
        [JsonPropertyName("first_name")]
        [DefaultValue("Đạt")]
        [MaxLength(100)]
        public string? FirstName { get; set; } = null;
        [DefaultValue("Nguyễn")]
        [JsonPropertyName("last_name")]
        [MaxLength(100)]
        public string? LastName { get; set; } = null;
        [JsonPropertyName("phone_number")]
        [DefaultValue("0123456789")]
        [Phone]
        [MaxLength(15)]
        public string? PhoneNumber
        {
            get; set;
        }= null;
        [DefaultValue("example@gmail.com")]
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

        [JsonPropertyName("address")]
        [DefaultValue("123 Đường ABC, Phường XYZ, Quận 1,Tp.HCM")]
        public string? Address { get; set; } = null;
        [JsonPropertyName("user_id")]
        [DefaultValue(null)]
        public long? UserId 
        {
            get; set;
        } = null;
    }
}
