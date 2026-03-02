namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class VerifyTokenResponse
    {
       public VerifyTokenResponse(string token)
        {
            Token = token;
        }
        [DefaultValue("this is your token verify")]
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;
    }
}
