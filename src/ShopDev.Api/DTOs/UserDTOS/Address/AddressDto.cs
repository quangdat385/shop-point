namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class AddressDto
    {
        [JsonPropertyName("street_address")]
        [MaxLength(200)]
        [DefaultValue("123 Nguyen Trai Street")]
        public string? Street { get; set; } = null;

        [JsonPropertyName("ward")]
        [MaxLength(100)]
        [DefaultValue("Phuong Mai Ward")]
        [Required]
        public string Ward { get; set; } = string.Empty;  // Phường/Xã

        [JsonPropertyName("district")]
        [MaxLength(100)]
        [DefaultValue("Dong Da District")]
        public string? District { get; set; } = null;  // Quận/Huyện

        [JsonPropertyName("city")]
        [MaxLength(100)]
        [DefaultValue("Hanoi")]
        [Required]
        public string City { get; set; } = string.Empty;  // Thành phố/Tỉnh

        [JsonPropertyName("country")]
        [MaxLength(100)]
        [DefaultValue("Vietnam")]
        [Required]
        public string Country { get; set; } = "Việt Nam";

        [JsonPropertyName("postal_code")]
        [MaxLength(20)]
        [DefaultValue("100000")]
        public string PostalCode { get; set; } = string.Empty;  // Mã bưu chính
    }
}
