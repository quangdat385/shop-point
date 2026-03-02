namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToUserMenuResponseMapper
    {
        public static UserMenuResponse ToUserMenuResponse(this UserMenu userMenu)
        {
            return new UserMenuResponse
            {
                Id = userMenu.Id,
                MenuName = userMenu.MenuName,
                MenuPid = userMenu.MenuPid,
                MenuPrefix = userMenu.MenuPrefix,
                MenuUrl = userMenu.MenuUrl,
                UserCreated = userMenu.UserCreated,
                UserBase = userMenu.UserBase != null ? ToUserBaseResponseMapper.ToUserBaseResponse(userMenu.UserBase) : null,
                CreatedAt = userMenu.CreatedAt != default ? userMenu.CreatedAt : null,
                UpdatedAt = userMenu.UpdatedAt != default ? userMenu.UpdatedAt : null,
                                  
            };
        }
        public static List<UserMenuResponse> ToListUserMenuResponse(this List<UserMenu> userMenus)
        {
            var userMenuResponses = new List<UserMenuResponse>();
            foreach (var userMenu in userMenus)
            {
                userMenuResponses.Add(userMenu.ToUserMenuResponse());
            }
            return userMenuResponses;
        }
    }
}

