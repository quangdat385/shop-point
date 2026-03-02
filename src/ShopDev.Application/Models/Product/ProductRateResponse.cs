namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Application.Models;

    public class ProductRateResponse
    {
        [JsonPropertyName("product_id")]
        public long ProductId
        {
            get; set;
        }

        [JsonPropertyName("user_id")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("rating")]
        public int Rating
        {
            get; set;
        }

        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt
        {
            get; set;
        }

        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt
        {
            get; set;
        }

        [JsonPropertyName("user")]
        public UserBaseResponse? User
        {
            get; set;
        }

        [JsonPropertyName("product")]
        public SdProductResponse? Product
        {
            get; set;
        }
    }
}
