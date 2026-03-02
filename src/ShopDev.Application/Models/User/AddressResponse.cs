namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class AddressResponse
    {
        [DefaultValue(12345655)]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("user_id")]
        [DefaultValue(987654321)]
        public long UserId
        {
            get; set;
        }
        [JsonPropertyName("street")]
        [DefaultValue("123 Main St")]
        public string Street
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("ward")]
        [DefaultValue("Ward 1")]
        public string Ward
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("district")]
        [DefaultValue("District A")]
        public string? District
        {
            get; set;
        }
        [JsonPropertyName("city")]
        [DefaultValue("Metropolis")]
        public string City
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("country")]
        [DefaultValue("Countryland")]
        public string Country
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("postal_code")]
        [DefaultValue("12345")]
        public string PostalCode
        {
            get; set;
        } = string.Empty;
        [JsonPropertyName("created_at")]
        [DefaultValue("2023-01-01T00:00:00Z")]
        public DateTime? CreatedAt
        {
            get; set;
        }
        [JsonPropertyName("updated_at")]
        [DefaultValue("2023-01-01T00:00:00Z")]
        public DateTime? UpdatedAt
        {
            get; set;
        }
    }
}
