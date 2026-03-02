namespace ShopDev.Application.Interfaces
{
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Models;
    public interface IUserService
    {

        // User Verify
        Task<UserVerifyRes> GetUserVerifyByIdAsync(long id, CancellationToken ct = default);
        Task<UserVerifyRes> GetUserVerifyKeyAsync(string verifyKey, CancellationToken ct = default);
        Task<UserVerifyRes> GetUserVerifyKeyHashAsync(string verifyKeyHash, CancellationToken ct = default);
        Task<PaginationResponse<UserVerifyRes>> GetUserVerifiesByTypeAsync(int verifyType, int page, int limit, SortByRequest sortBy, CancellationToken ct = default);
        Task<PaginationResponse<UserVerifyRes>> GetListUserVerifyAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default);
        Task<UserVerifyRes> AddUserVerifyAsync(UserVerify userVerify, CancellationToken ct = default);
        Task<UserVerifyRes> UpdateUserVerifyAsync(UserVerify userVerify, CancellationToken ct = default);
        Task<UserVerifyRes> SetIsVerifidUserVerifyAsync(long id,int isVerified, CancellationToken ct = default);
        Task<UserVerifyRes> SetIsDeletedUserVerifyAsync(long id, int isDeleted, CancellationToken ct = default);
        Task<bool> DeleteUserVerifyAsync(string verifyKey, CancellationToken ct = default);
        // User Info
        Task<UserInfoResponse> GetUserInfByIdAsync(long id, CancellationToken ct = default);
        Task<PaginationResponse<UserInfoResponse>> GetListUserInfoAsync(int page, int limit, bool isAuthencation, SortByRequest sortBy, CancellationToken ct = default);
        Task<UserInfoResponse> GetUserInfoByAccountAsync(string userAccount, CancellationToken ct = default);
        Task<UserInfoResponse> CreateUserInfoAsync(UserInfo userInfo, CancellationToken ct = default);
        Task<UserInfoResponse> UpdateUserInfoAsync(UserInfo userInfo,bool isAdmin = false, CancellationToken ct = default);
        Task<bool> DeleteUserInfoAsync(long id, CancellationToken ct = default);
        /// <summary>
        /// Search users by nickname for add friend feature
        /// Returns public info only: Id, Nickname, Avatar, State
        /// </summary>
        Task<List<UserSearchResponse>> SearchUsersByNicknameAsync(string nickname, int page = 1, int limit = 10, CancellationToken ct = default);
        // User Session
        Task<UserSessionResponse> GetUserSessionByJtiAsync(string jti, CancellationToken cancellationToken = default);
        Task<UserSessionResponse> GetUserSessionByDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default);
        Task<List<UserSessionResponse>> GetUserSessionByUserIdAsync(
            long userId,
            bool isRevoked,
            DateTime expireAt,
            CancellationToken cancellationToken = default);
        Task<List<UserSessionResponse>> GetUserSessionsByUserIdAsync(long userId, bool isRevoked, CancellationToken cancellationToken = default);
        Task<PaginationResponse<UserSessionResponse>> GetListUserSessionAsync(
            bool isRevoked,
            int page,
            int limit,
            SortByRequest sortBy,
            CancellationToken cancellationToken = default);
       
        Task<UserSessionResponse> CreateUserSessionAsync(UserSession userSession, CancellationToken cancellationToken = default);
        Task<UserSessionResponse> UpdateUserSessionAsync(UserSession userSession, CancellationToken cancellationToken = default);
        Task<bool> LogoutUserSessionAsync (long userId, string deviceId, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserSessionAsync(long id, CancellationToken cancellationToken = default);
        // User Role
        Task<UserRoleResponse> GetUserRoleByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<UserRoleResponse> GetUserRoleByNameAsync(string roleName, CancellationToken cancellationToken = default);
        Task<List<UserRoleResponse>> GetUserRoleByUserCreatedAsync(long userCreated, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<List<UserRoleResponse>> GetAllUserRoleAsync(SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<List<UserRoleResponse>> GetListUserRoleByIdsAsync(List<long> ids, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<UserRoleResponse> AddUserRoleAsync(UserRole entity, CancellationToken cancellationToken = default);
        Task<UserRoleResponse> UpdateUserRoleAsync(UserRole entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteUserRoleAsync(long id, CancellationToken cancellationToken = default);
        // User Base
        Task<UserBaseResponse> GetUserBaseByIdAsync(long id, CancellationToken ct = default);
        Task<UserBaseResponse> GetUserBaseByUserAcctAsync(string userAcct, CancellationToken ct = default);
        Task<List<UserUserRoleResponse>> GetUserRolesByUserIdAsync(long userId, CancellationToken ct = default);
        Task<List<UserUserRole>> GrantRolesAsync(long userId, List<long> roleIds, CancellationToken ct = default);
        Task<PaginationResponse<UserBaseResponse>> GetAllUserBaseAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default);
        Task<UserBaseResponse> AddUserBaseAsync(UserBase entity, CancellationToken ct = default);
        Task<UserBaseResponse> CreateUserBaseWithRolesAsync(UserBase entity, List<string> roleNames, CancellationToken ct = default);
        Task<UserBaseResponse> UpdateUserBaseAsync(UserBase entity, CancellationToken ct = default);
        Task<bool> DeleteUserBaseAsync(long id, CancellationToken ct = default);
        //User Menu
        Task<UserMenuResponse> GetUserMenuByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<UserMenuResponse> GetUserMenuByMenuNameAsync(string menuName, CancellationToken cancellationToken = default);
        Task<UserMenuResponse> GetUserMenuByMenuPidAsync(string menuPid, CancellationToken cancellationToken = default);
        Task<UserMenuResponse> GetUserMenuByMenuPrefixAsync(string menuPrefix, CancellationToken cancellationToken = default);
        Task<PaginationResponse<UserMenuResponse>> GetUserMenuByUserCreatedAsync(long userCreated, int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<PaginationResponse<UserMenuResponse>> GetAllUserMenusAsync(int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<UserMenuResponse> AddUserMenuAsync(UserMenu userMenu, CancellationToken ct = default);
        Task<UserMenuResponse> UpdateUserMenuAsync(UserMenu userMenu, CancellationToken ct = default);
        Task<bool> DeleteUserMenuAsync(long id, CancellationToken ct = default);
        // Customer
        Task<CustomerResponse> GetCustomerByIdAsync(long id, CancellationToken ct = default);
        Task<CustomerResponse> GetCustomerByUserIdAsync(long userId, CancellationToken ct = default);
        Task<CustomerResponse> GetCustomerByPhoneNumberAsync(string phoneNumber, CancellationToken ct = default);
        Task<CustomerResponse> GetCustomerByEmailAsync(string email, CancellationToken ct = default);
        Task<PaginationResponse<CustomerResponse>> GetAllCustomersAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken ct = default);
        Task<CustomerResponse> AddCustomerAsync(Customer customer, CancellationToken ct = default);
        Task<CustomerResponse> UpdateCustomerAsync(Customer customer, CancellationToken ct = default);
        Task<bool> DeleteCustomerAsync(long id, CancellationToken ct = default);
        // Address

        Task<AddressResponse> GetAddressByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<List<AddressResponse>> GetAddressByUserIdAsync(long userId, SortByRequest sortBy, CancellationToken cancellationToken = default);
        Task<PaginationResponse<AddressResponse>> GetAllAddressAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken cancellationToken = default);
        Task<AddressResponse> AddAddressAsync(Address address, CancellationToken ct = default);
        Task<AddressResponse> UpdateAddressAsync(Address address, CancellationToken ct = default);
        Task<bool> DeleteAddressAsync(long id, CancellationToken ct = default);
        // User Two Factor Auth
        Task<UserTwoFactorResponse> GetUserTwoFactorByIdAsync(long id, CancellationToken ct = default);
        Task<PaginationResponse<UserTwoFactorResponse>> GetAllUserTwoFactorsAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default);
        Task<UserTwoFactorResponse> AddUserTwoFactorAsync(UserTwoFactor entity, CancellationToken ct = default);
        Task<UserTwoFactorResponse> UpdateUserTwoFactorAsync(UserTwoFactor entity, CancellationToken ct = default);
        Task<bool> DeleteUserTwoFactorAsync(long id, CancellationToken ct = default);
        Task<UserTwoFactorResponse> GetUserTwoFactorByUserIdAsync(long userId, CancellationToken ct = default);
        // permission
        Task<bool> HasPermissionAsync(long userId, string permissionCode, CancellationToken ct = default);
        Task<List<string>> GetUserPermissionsAsync(long userId, CancellationToken ct = default);
        Task<List<string>> GetRolePermissionsAsync(string roleName, CancellationToken ct = default);
        Task AssignPermissionToRoleAsync(long roleId, long permissionId, long grantedBy, CancellationToken ct = default);
        Task RemovePermissionFromRoleAsync(long roleId, long permissionId, CancellationToken ct = default);


    }
}
