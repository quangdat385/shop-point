using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;

namespace ShopDev.Domain.Entities
{
    public class UserInfo
    {
        public long Id { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
           ErrorMessage = "Email không hợp lệ.")]
        public string UserAccount { get; set; } = string.Empty;
        [MaxLength(255)]
        public string? UserNickname { get; set; }
        [MaxLength(255)]
        public string? UserAvatar { get; set; }
        public int UserState { get; set; } =0;
        public int UserGender { get; set; } =0;
        [MaxLength(20)]
        public string? UserMobile { get; set; }
        public DateTime? UserBirthday { get; set; }
        [MaxLength(255)]
        [EmailAddress]
        public string? UserEmail { get; set; }
        public bool UserIsAuthentication { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
