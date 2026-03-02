using ShopDev.Domain.Entities;
using ShopDev.Application.Models;
namespace ShopDev.Application.Mapper
{
    public class ToUserLoginMapper
    {
        public static UserLogin toUserLoginMapper(UserBase userBase)
        {
            var userRoles = userBase.UserRoles;
            List<string> Roles = new List<string>();
            foreach (var userUserRole in userRoles)
            {
                if (userUserRole.UserRole != null)
                    Roles.Add(userUserRole.UserRole.RoleName);
            }
            return new UserLogin
            {
                Id = userBase.Id,
                UserAccount = userBase.UserAccount,
                Roles = Roles.ToArray()
            };
        }
    }
}
