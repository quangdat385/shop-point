namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Linq;
    using System.Collections.Generic;
    public class ToUserTwoFactorResponseMapper
    {
        public static UserTwoFactorResponse ToUserTwoFactorResponse(UserTwoFactor userTwoFactor)
        {
            return new UserTwoFactorResponse
            {
                Id = userTwoFactor.Id,
                UserId = userTwoFactor.UserId,
                TwoFactorAuthType = userTwoFactor.TwoFactorAuthType,
                TwoFactorAuthSecret = userTwoFactor.TwoFactorAuthSecret,
                TwoFactorPhone = userTwoFactor.TwoFactorPhone,
                TwoFactorEmail = userTwoFactor.TwoFactorEmail!= null ? userTwoFactor.TwoFactorEmail : null,
                TwoFactorIsActive = userTwoFactor.TwoFactorIsActive,
                CreatedAt = userTwoFactor.CreatedAt != default ? userTwoFactor.CreatedAt : null,
                UpdatedAt = userTwoFactor.UpdatedAt != default ? userTwoFactor.UpdatedAt : null
            };
        }
        public static List<UserTwoFactorResponse> ToUserTwoFactorResponseList(List<UserTwoFactor> userTwoFactorList)
        {
            return userTwoFactorList.Select(userTwoFactor => ToUserTwoFactorResponse(userTwoFactor)).ToList();
        }
    }
}
