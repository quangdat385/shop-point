namespace ShopDev.Api.DTOs
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    public class GrantRolesDto
    {
        [Required]
        [JsonPropertyName("role_ids")]
        public List<long> RoleIds { get; set; } = new();
    }
}
