namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;
    public class StringMessageResponse
    {
       public StringMessageResponse(string message)
        {
            Message = message;
        }
        [DefaultValue("Method Successfully")]
        [JsonPropertyName("message")]
        [Required]
        public string Message { get; set; } = string.Empty;
    }
}
