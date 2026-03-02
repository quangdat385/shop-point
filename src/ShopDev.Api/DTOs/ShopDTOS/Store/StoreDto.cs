namespace ShopDev.Api.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class StoreDto
    {
        [JsonPropertyName("storeName")]
        [Required]
        public string StoreName
        {
            get; set;
        } = string.Empty;

        [JsonPropertyName("shopId")]
        [Required]
        public long ShopId
        {
            get; set;
        }
    }
}
