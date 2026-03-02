namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToGroupUserResponseMapper
    {
        public static GroupUserResponse ToGroupUserResponse(this GroupUser groupUser)
        {
            return new GroupUserResponse
            {
                GroupId = groupUser.GroupId,
                UserId =  groupUser.UserId,
                NickName = groupUser.NickName,
                Avatar = groupUser.Avatar,
                IsDeleted = groupUser.IsDeleted,
                LastMessage = groupUser.LastMessage != default ? groupUser.LastMessage : null,
                Group = groupUser.Group != null ? groupUser.Group : null!,
                UserBase = groupUser.UserBase != null ? groupUser.UserBase : null,
                CreatedAt = groupUser.CreatedAt != default ? groupUser.CreatedAt : null!,
                UpdatedAt = groupUser.UpdatedAt != default ? groupUser.UpdatedAt : default

            };
        }
    }
}
