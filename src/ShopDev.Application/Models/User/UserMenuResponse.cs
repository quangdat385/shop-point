namespace ShopDev.Application.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using ShopDev.Domain.Entities;
    public class UserMenuResponse
    {
        [DefaultValue(1666666666666)]
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }
        [JsonPropertyName("menu_name")]
        [DefaultValue("example_menu_name")]
        public string MenuName { get; set; } = string.Empty;

        [JsonPropertyName("menu_pid")]
        [DefaultValue("example_menu_pid")]
        public string MenuPid { get; set; } = string.Empty;

        [JsonPropertyName("menu_prefix")]
        [DefaultValue("example_menu_prefix")]
        public string MenuPrefix { get; set; } = string.Empty;

        [JsonPropertyName("menu_url")]
        [DefaultValue("example_menu_url")]
        public string MenuUrl { get; set; } = string.Empty;

        [JsonPropertyName("user_created")]
        [DefaultValue(1234566666)]
        public long UserCreated
        {
            get; set;
        }
        [JsonPropertyName("created_at")]
        [DefaultValue(null)]
        public DateTime? CreatedAt
        {
            get; set;
        }= null;
        [JsonPropertyName("updated_at")]
        [DefaultValue(null)]
        public DateTime? UpdatedAt
        {
            get; set;
        } = null;

        [JsonPropertyName("user_base")]
        [DefaultValue(null)]
        public UserBaseResponse? UserBase
        {
            get; set;
        } = null;
    }
}
