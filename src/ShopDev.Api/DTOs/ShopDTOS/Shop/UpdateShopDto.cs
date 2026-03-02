namespace ShopDev.Application.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateShopDto
    {
        [JsonPropertyName("shopName")]
        [DefaultValue(null)]
        public string? ShopName
        {
            get; set;
        } = null;

        [DefaultValue(null)]
        [JsonPropertyName("ownerId")]
        public long? OwnerId
        {
            get; set;
        } = null;

        [JsonPropertyName("status")]
        [DefaultValue(null)]
        public int? Status
        {
            get; set;
        } = null;
        [JsonPropertyName("isDeleted")]
        [DefaultValue(null)]
        public bool? IsDeleted { get; set; } = null;
    }
}
