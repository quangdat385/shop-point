namespace ShopDev.Api.DTOs
{

    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class UpdateIsDeletedDto
    {
        [Required]
        [JsonPropertyName("id")]
        [DefaultValue(123456)]
        public long Id { get; set; }

        [Range(0, 1)]
        [DefaultValue(0)]
        [JsonPropertyName("is_deleted")]
        public int IsDeleted
        {
            get; set;
        }
    }
}
