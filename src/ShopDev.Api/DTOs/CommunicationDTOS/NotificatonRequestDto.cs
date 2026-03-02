namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    public class NotificationRequestDto
    {
        [Required]
        public long From
        {
            get; set;
        }
        [DefaultValue(null)]
        public long? To
        {
            get; set;
        } = null;
        public string Content
        {
            get; set;
        } = "{}";
    }
}
