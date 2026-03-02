namespace ShopDev.Application.Models
{
    using ShopDev.Domain.Entities;
    public class ToUserFriendResponseMapper
    {
       public static UserFriendResponse ToUserFriendResponse(UserFriend userFriend)
        {
            return new UserFriendResponse
            {
                Id = userFriend.Id,
                UserId = userFriend.UserId,
                FriendId = userFriend.FriendId,
                Status = userFriend.Status,
                CreatedAt = userFriend.CreatedAt != default ? userFriend.CreatedAt : default,
                UpdatedAt = userFriend.UpdatedAt != default ? userFriend.UpdatedAt : default
            };
        }
    }
}
