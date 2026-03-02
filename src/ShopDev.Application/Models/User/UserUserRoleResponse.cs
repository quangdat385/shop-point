namespace ShopDev.Application.Models
{
    public class UserUserRoleResponse
    {
        public long UserId
        {
            get; set;
        }
        public long RoleId
        {
            get; set;
        }
        public UserRoleResponse? UserRole
        {
            get; set;
        }
        public UserBaseResponse? UserBase
        {
            get; set;
        }
    }

}
