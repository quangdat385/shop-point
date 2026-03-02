namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    using System.Collections.Generic;
    using ShopDev.Domain.Entities;
    public class UserBaseResponse
    {
        [DefaultValue(1234566)]
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [DefaultValue("example_user_account")]
        [JsonPropertyName("user_account")]
        public string UserAccount { get; set; } = string.Empty;

        [DefaultValue(0)] // fixed the syntax for DefaultValue attribute`
        [JsonPropertyName("is_two_factor_enabled")]
        public int IsTwoFactorEnabled { get; set; } = 0;

        [DefaultValue(null)]
        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("user_roles")]
        public List<UserRoleResponse>? UserRoles { get; set; } = null;

        [DefaultValue(null)]
        [JsonPropertyName("user_menus")]
        public List<UserMenu>? UserMenus { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("user_two_factor")]
        public UserTwoFactor? UserTwoFactor { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("group_users")]
        public List<GroupUser>? GroupUsers { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("socket_infos")]
        public List<SocketInfo>? SocketInfos { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("messages")]
        public List<Message>? Messages { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("payments")]
        public List<ShopDev.Domain.Entities.Payment>? Payments { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("notification_reads")]
        public List<MessageRead>? MessageReads { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("notifications")]
        public List<NotificationRead>? NotificationReads { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("orders")]
        public List<Order>? Orders { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("carts")]
        public List<Cart>? Carts
        {
            get; set;
        } = null;
        [DefaultValue(null)]
        [JsonPropertyName("shops")]
        public List<Shop>? Shops { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("addresses")]
        public List<Address>? Addresses { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("shop_managers")]
        public List<ShopManager>? ShopManagers { get; set; } = null;
        [DefaultValue(null)]
        [JsonPropertyName("user_sessions")]
        public List<UserSession>? UserSessions { get; set; } = null;
        [JsonPropertyName("inventories")]
        [DefaultValue(null)]
        public List<InventoryResponse>? Inventories { get; set; } = null;
    }
}
