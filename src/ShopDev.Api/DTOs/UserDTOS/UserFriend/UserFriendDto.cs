namespace ShopDev.Api.DTOs
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    public class UserFriendDto
    {
        [Required]
        public long UserId { get; set; }
        [Required]
        public long FriendId { get; set; }
    }
}
