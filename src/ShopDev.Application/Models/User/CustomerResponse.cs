namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using ShopDev.Domain.Entities;
    using System.Text.Json.Serialization;
    public class CustomerResponse
    {
        [DefaultValue(12345655)]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        [DefaultValue("John")]
        [JsonPropertyName("first_name")]
        public string FirstName
        {
            get; set;
        } = string.Empty;
        [DefaultValue("Smith")]
        [JsonPropertyName("last_name")]
        public string LastName
        {
            get; set;
        } = string.Empty;
        [DefaultValue("example@gmail.com")]
        [JsonPropertyName("email")]
        public string? Email
        {
            get; set;
        }
        [DefaultValue("+1234567890")]
        [JsonPropertyName("phone_number")]
        public string PhoneNumber
        {
            get; set;
        } = string.Empty;
        [DefaultValue("123 Main St, City, Country")]
        [JsonPropertyName("address")]
        public string Address
        {
            get; set;
        } = string.Empty;
        [DefaultValue("John Smith")]
        [JsonPropertyName("full_name")]
        public string FullName 
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("user_id")]
        [DefaultValue(987654321)]
        public long? UserId
        {
            get; set;
        }
        [JsonPropertyName("created_at")]
        [DefaultValue("2023-01-01T00:00:00Z")]
        public DateTime? CreatedAt
        {
            get; set;
        }
        [JsonPropertyName("updated_at")]
        [DefaultValue("2023-01-02T00:00:00Z")]
        public DateTime? UpdatedAt
        {
            get; set;
        }
    }
}
