namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;

    public static class ToUserSearchResponseMapper
    {
        public static UserSearchResponse ToUserSearchResponse(UserInfo userInfo)
        {
            return new UserSearchResponse
            {
                Id = userInfo.Id,
                UserNickname = userInfo.UserNickname,
                UserAvatar = userInfo.UserAvatar,
                UserState = userInfo.UserState,
                UserAccount = MaskUserAccount(userInfo.UserAccount)
            };
        }

        public static List<UserSearchResponse> ToUserSearchResponseList(List<UserInfo> userInfos)
        {
            return userInfos.Select(ToUserSearchResponse).ToList();
        }

        /// <summary>
        /// Ẩn một phần username để bảo vệ quyền riêng tư
        /// Ví dụ: "john.doe@email.com" -> "jo***@email.com"
        /// </summary>
        private static string? MaskUserAccount(string? userAccount)
        {
            if (string.IsNullOrEmpty(userAccount))
                return null;

            // Nếu là email
            if (userAccount.Contains('@'))
            {
                var parts = userAccount.Split('@');
                var localPart = parts[0];
                var domain = parts.Length > 1 ? parts[1] : "";

                if (localPart.Length <= 2)
                    return $"{localPart}***@{domain}";

                return $"{localPart[..2]}***@{domain}";
            }

            // Nếu là username thường
            if (userAccount.Length <= 3)
                return $"{userAccount}***";

            return $"{userAccount[..3]}***";
        }
    }
}
