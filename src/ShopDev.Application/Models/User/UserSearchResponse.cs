namespace ShopDev.Application.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using System.Text.Json.Serialization;
    /// <summary>
    /// Response DTO cho search user - chỉ chứa thông tin công khai cần thiết
    /// Dùng cho chức năng tìm kiếm user để add friend
    /// </summary>
    public class UserSearchResponse
    {
        /// <summary>
        /// User ID - cần thiết để gửi friend request
        /// </summary>
        [JsonPropertyName("id")]
        public long Id
        {
            get; set;
        }

        /// <summary>
        /// Nickname hiển thị của user
        /// </summary>
        [JsonPropertyName("nickname")]
        public string? UserNickname
        {
            get; set;
        }


        /// <summary>
        /// Avatar URL của user
        /// </summary>
        [JsonPropertyName("avatar")]
        public string? UserAvatar
        {
            get; set;
        }

        /// <summary>
        /// Trạng thái online/offline (optional)
        /// 0 = Offline, 1 = Online, 2 = Away, 3 = Busy
        /// </summary>
        [JsonPropertyName("user_state")]
        public int? UserState
        {
            get; set;
        }

        /// <summary>
        /// User account (username) - có thể ẩn một phần nếu cần
        /// </summary>
        [JsonPropertyName("user_account")]
        public string? UserAccount
        {
            get; set;
        }
    }
}
