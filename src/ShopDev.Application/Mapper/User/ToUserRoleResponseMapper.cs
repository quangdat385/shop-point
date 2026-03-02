namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    public static class ToUserRoleResponseMapper
    {
        public static UserRoleResponse ToUserRoleResponse(UserRole userRole)
        {
           return new UserRoleResponse
           {
               Id = userRole.Id,
               RoleName = userRole.RoleName,
               RoleDescription = userRole.RoleDescription,
               UserCreated = userRole.UserCreated,
               UserMenus = userRole.RoleMenus != null && userRole.RoleMenus.Count > 0
                   ? ToUserMenuResponseMapper.ToListUserMenuResponse(
                       userRole.RoleMenus
                           .Where(urm => urm.UserMenu != null)
                           .Select(urm => urm.UserMenu!)
                           .Select(um => new UserMenu
                           {
                               Id = um.Id,
                               MenuName = um.MenuName,
                               MenuPid = um.MenuPid,
                               MenuPrefix = um.MenuPrefix,
                               MenuUrl = um.MenuUrl,
                               UserCreated = um.UserCreated
                           })
                           .ToList())
                   : null,
               CreatedAt = userRole.CreatedAt != default ? userRole.CreatedAt : null,
               UpdatedAt = userRole.UpdatedAt != default ? userRole.UpdatedAt : null,
           };
        }
        public static List<UserRoleResponse> ToUserRoleResponseList(List<UserRole> userRoles)
        {
            var responseList = new List<UserRoleResponse>();
            foreach (var userRole in userRoles)
            {
                responseList.Add(ToUserRoleResponse(userRole));
            }
            return responseList;
        }
    }
}
