namespace ShopDev.Application.Models
{

    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;

    public class ProductLocationResponse
    {
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("location_id")]
        public long LocationId
        {
            get; set;
        }

        [JsonPropertyName("location")]
        [DefaultValue(null)]
        public LocationResponse? Location
        {
            get; set;
        }

        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        }

        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        }
    }

}
