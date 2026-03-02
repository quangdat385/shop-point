namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToUserInfoResMapper
    {
        public static UserInfoResponse ToUserInfoRes(this UserInfo userInfo)
        {
            return new UserInfoResponse
            {
                Id = userInfo.Id,
                UserAccount = userInfo.UserAccount,
                UserNickname = userInfo.UserNickname,
                UserAvatar = userInfo.UserAvatar,
                UserState = userInfo.UserState,
                UserGender = userInfo.UserGender,
                UserMobile = userInfo.UserMobile,
                UserBirthday = userInfo.UserBirthday,
                UserEmail = userInfo.UserEmail,
                UserIsAuthentication = userInfo.UserIsAuthentication
            };
        }
        public static List<UserInfoResponse> ToListUserInfoResMapper(this List<UserInfo> userInfos)
        {
            var userInfoResponses = new List<UserInfoResponse>();
            foreach (var userInfo in userInfos)
            {
                userInfoResponses.Add(userInfo.ToUserInfoRes());
            }
            return userInfoResponses;
        }
    }
}
