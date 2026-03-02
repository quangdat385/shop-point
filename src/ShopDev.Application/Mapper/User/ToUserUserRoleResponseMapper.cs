namespace ShopDev.Application.Mapper
{
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Mapper;
    using ShopDev.Application.Models;
    public class ToUserUserRoleResponseMapper
    {
        public static UserUserRoleResponse ToUserUserRoleResponse(UserUserRole userUserRole)
        {
            var userRole = userUserRole.UserRole!= null
                ? ToUserRoleResponseMapper.ToUserRoleResponse(new UserRole
                {
                    Id = userUserRole.UserRole.Id,
                    RoleName = userUserRole.UserRole.RoleName,
                    RoleDescription = userUserRole.UserRole.RoleDescription,
                    UserCreated = userUserRole.UserRole.UserCreated,
                    RoleMenus = userUserRole.UserRole.RoleMenus,
                    CreatedAt = default,
                    UpdatedAt = default,
                }) : null;

            return new UserUserRoleResponse
            {
                UserId = userUserRole.UserId,
                RoleId = userUserRole.RoleId,
                UserRole = userRole
            };

        }
        public static List<UserUserRoleResponse> ToUserUserRoleResponseList(List<UserUserRole> userUserRoles)
        {
            var responseList = new List<UserUserRoleResponse>();
            foreach (var userUserRole in userUserRoles)
            {
                responseList.Add(ToUserUserRoleResponse(userUserRole));
            }
            return responseList;
        }
    }
}
