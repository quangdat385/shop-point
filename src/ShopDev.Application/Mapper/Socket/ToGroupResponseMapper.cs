namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToGroupResponseMapper
    {
        public static GroupResponse ToGroupResponse(Group group)
        {
            return new Models.GroupResponse
            {
                Id = group.Id,
                Title = group.Title,
                Description = group.Description,
                Type = group.Type,
                Background = group.Background,
                Emoji = group.Emoji,
                IsDeleted = group.IsDeleted,
                GroupUsers = group.GroupUsers != default ? group.GroupUsers : null!,
                Messages = group.Messages != default ? group.Messages : default!,
                CreatedAt = group.CreatedAt != default ? group.CreatedAt : default!,
            };
        }
    }
}
