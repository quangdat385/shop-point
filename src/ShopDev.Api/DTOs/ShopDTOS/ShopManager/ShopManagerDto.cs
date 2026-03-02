namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class ShopManagerDto
    {
        [Required]
        [JsonPropertyName("userId")]
        public long UserId
        {
            get; set;
        }

        [JsonPropertyName("shopId")]
        [Required]
        public long? ShopId
        {
            get; set;
        } = null;

        [JsonPropertyName("storeId")]
        [DefaultValue(null)]
        public long? StoreId
        {
            get; set;
        } = null;
    }
}
