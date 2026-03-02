using System.ComponentModel.DataAnnotations;
using System;
using System.ComponentModel;
namespace ShopDev.Domain.Entities
{
    public class UserTwoFactor
    {
        public long Id
        {
            get; set;
        }
        [Required]
        public long UserId
        {
            get; set;
        }
        public int TwoFactorAuthType { get; set; } = 0;
        [MaxLength(100)]
        public string? TwoFactorAuthSecret
        {
            get; set;
        }
        public string? TwoFactorPhone
        {
            get; set;
        } = null;
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
           ErrorMessage = "Email không hợp lệ.")]
        public string? TwoFactorEmail
        {
            get; set;
        } = null;
        public int TwoFactorIsActive { get; set; } = 0;
        public DateTime CreatedAt
        {
            get; set;
        }
        public DateTime UpdatedAt
        {
            get; set;
        }
        public UserBase? UserBase
        {
            get; set;
        }
    }
}
