using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System;
using System.ComponentModel;

namespace ShopDev.Domain.Entities
{
    public class UserVerify
    {
        public long Id
        {
            get; set;
        }
        [StringLength(6, MinimumLength = 6)]
        public string VerifyOtp { get; set; } = string.Empty;
        [Required]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        [RegularExpression(@"^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)[0-9a-zA-Z]@))" +
                          @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]*\.)+[a-zA-Z]{2,24}))$",
           ErrorMessage = "Email không hợp lệ.")]
        public string VerifyKey { get; set; } = string.Empty;
        [Required]
        public string VerifyKeyHash { get; set; } = string.Empty;
        public int VerifyType { get; set; } = 1;
        public int IsVerified { get; set; } = 0;
        public int IsDeleted { get; set; } = 0;
        public DateTime CreatedAt
        {
            get; set;
        }
        public DateTime UpdatedAt
        {
            get; set;
        }
    }
}
