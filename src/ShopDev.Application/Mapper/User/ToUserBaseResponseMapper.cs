namespace ShopDev.Application.Models
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;
    using ShopDev.Application.Mapper;

    public class ToUserBaseResponseMapper
    {
        public static UserBaseResponse ToUserBaseResponse(UserBase userBase)
        {
            if (userBase == null)
            {
                return null!;
            }
            
            List<UserRoleResponse> userRoles = new List<UserRoleResponse>()!;
            if (userBase.UserRoles?.Count > 0)
            {
                var roles = userBase.UserRoles.Select(uur => uur.UserRole).ToList();
                foreach (var role in roles)
                {
                    if (role != null)
                    {
                        UserRole newRole = new UserRole
                        {
                            Id = role.Id,
                            RoleName = role.RoleName,
                            RoleDescription = role.RoleDescription,
                            UserCreated = role.UserCreated,
                            RoleMenus = role.RoleMenus,
                            CreatedAt = default,
                            UpdatedAt = default,
                        };
                        userRoles.Add(ToUserRoleResponseMapper.ToUserRoleResponse(newRole));
                    }
                }
            }   

            return new UserBaseResponse
            {
                Id = userBase.Id,
                UserAccount = userBase.UserAccount,
                IsTwoFactorEnabled = userBase.IsTwoFactorEnabled,
                CreatedAt = userBase.CreatedAt,
                UpdatedAt = userBase.UpdatedAt,

                // Only set if loaded (not empty)
                UserRoles = userBase.UserRoles?.Count > 0 ? userRoles : null,
                UserMenus = userBase.UserMenus?.Count > 0 ? userBase.UserMenus : null,
                UserTwoFactor = userBase.UserTwoFactor,
                GroupUsers = userBase.GroupUsers?.Count > 0 ? userBase.GroupUsers : null,
                SocketInfos = userBase.SocketInfos?.Count > 0 ? userBase.SocketInfos : null,
                Messages = userBase.Messages?.Count > 0 ? userBase.Messages : null,
                MessageReads = userBase.MessageReads?.Count > 0 ? userBase.MessageReads : null,
                NotificationReads = userBase.NotificationReads?.Count > 0 ? userBase.NotificationReads : null,
                Carts = userBase.Carts?.Count > 0 ? userBase.Carts : null,
                Orders = userBase.Orders?.Count > 0 ? userBase.Orders : null,
                Shops = userBase.Shops?.Count > 0 ? userBase.Shops : null,
                Addresses = userBase.Addresses?.Count > 0 ? userBase.Addresses : null,
                ShopManagers = userBase.ShopManagers?.Count > 0 ? userBase.ShopManagers : null,
                Payments = userBase.Payments?.Count > 0 ? userBase.Payments : null,
                UserSessions = userBase.UserSessions?.Count > 0 ? userBase.UserSessions : null,
                Inventories = userBase.Inventories?.Count > 0 ? ToInventoryResponseMapper.ToInventoryResponseList(userBase.Inventories) : new List<InventoryResponse>()
            };
        }

        /// <summary>
        /// Convert to simple response without circular references
        /// </summary>

        public static List<UserBaseResponse> ToUserBaseResponseList(List<UserBase> userBases)
        {
            var responseList = new List<UserBaseResponse>();
            foreach (var userBase in userBases)
            {
                responseList.Add(ToUserBaseResponse(userBase));
            }
            return responseList;
        }
    }
}

