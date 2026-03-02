namespace ShopDev.Application.DTOs
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class ShopDto
    {
        [JsonPropertyName("shopName")]
        [Required]
        public string ShopName
        {
            get; set;
        } = string.Empty;
        [Required]
        [JsonPropertyName("ownerId")]
        public long OwnerId
        {
            get; set;
        }
        [JsonPropertyName("status")]
        public int Status
        {
            get; set;
        } = 0;
        [JsonPropertyName("isDeleted")]
        public bool IsDeleted { get; set; } = false;
    }
}
