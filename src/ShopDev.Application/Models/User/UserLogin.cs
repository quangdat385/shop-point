using System.Text.Json.Serialization;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ShopDev.Application.Models
{
    public class UserLogin
    {

        [DefaultValue(156465)]
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [DefaultValue("example@gmail.com")]
        [JsonPropertyName("user_account")]
        public string UserAccount { get; set; } = string.Empty;
        [DefaultValue(new[] { "User" })]
        [JsonPropertyName("roles")]
        public string[] Roles { get; set; } = Array.Empty<string>();
    }
}
