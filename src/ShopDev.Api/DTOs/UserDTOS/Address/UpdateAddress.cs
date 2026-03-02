namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateAddressDto
    {
        [JsonPropertyName("id")]
        [Required]
        [DefaultValue(100001)]
        public long Id { get; set;
        }
        [JsonPropertyName("street_address")]
        [MaxLength(200)]
        [DefaultValue("123 Nguyen Trai Street")]
        public string? Street { get; set; } = null;
        [JsonPropertyName("ward")]
        [MaxLength(100)]
        [DefaultValue("Phuong Mai Ward")]
        public string? Ward { get; set; } = null;  // Phường/Xã
        [JsonPropertyName("district")]
        [MaxLength(100)]
        [DefaultValue("Dong Da District")]
        public string? District { get; set; } = null;  // Quận/Huyện
        [JsonPropertyName("city")]
        [MaxLength(100)]
        [DefaultValue("Hanoi")]
        public string? City { get; set; } = null;  // Thành phố/Tỉnh
        [JsonPropertyName("country")]
        [MaxLength(100)]
        [DefaultValue("Vietnam")]
        public string? Country { get; set; } = null;
        [JsonPropertyName("postal_code")]
        [MaxLength(20)]
        [DefaultValue("100000")]
        public string? PostalCode { get; set; } = null;  // Mã bưu chính
    }
}
