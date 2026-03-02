namespace ShopDev.Application.Mapper
{
    using System;
    using System.Text.Json.Serialization;
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    public class ToUserVerifyResMapper
    {
        public static UserVerifyRes toUserVerifyResMapper(UserVerify userVerify)
        {
            return new UserVerifyRes
            {
                Id = userVerify.Id,
                VerifyOtp = userVerify.VerifyOtp ?? string.Empty,
                VerifyKey = userVerify.VerifyKey,
                VerifyKeyHash = userVerify.VerifyKeyHash,
                VerifyType = userVerify.VerifyType,
                IsVerified = userVerify.IsVerified,
                IsDeleted = userVerify.IsDeleted
            };
        }
        public static List<UserVerifyRes> ToListUserVerifyResMapper(List<UserVerify> userVerifies)
        {
            List<UserVerifyRes> userVerifyResList = new List<UserVerifyRes>();
            foreach (var userVerify in userVerifies)
            {
                userVerifyResList.Add(toUserVerifyResMapper(userVerify));
            }
            return userVerifyResList;
        }
    }
}
