namespace ShopDev.Application.Mapper
{
    using System;
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Models;
    public static class ToUserSessionResponseMapper
    {
        public static UserSessionResponse ToUserSessionResponse(UserSession userSession)
        {
            return new UserSessionResponse
            {
                Id = userSession.Id,
                UserId = userSession.UserId,
                DeviceId = userSession.DeviceId,
                RefreshToken = userSession.RefreshToken,
                Jti = userSession.Jti,
                IpAddress = userSession.IpAddress,
                IsRevoked = userSession.IsRevoked,
                ExpireAt = userSession.ExpireAt
            };
        }
        public static List<UserSessionResponse> ToListUserSessionResponse(List<UserSession> userSessions)
        {
            var responseList = new List<UserSessionResponse>();
            foreach (var session in userSessions)
            {
                responseList.Add(ToUserSessionResponse(session));
            }
            return responseList;
        }
    }
}
