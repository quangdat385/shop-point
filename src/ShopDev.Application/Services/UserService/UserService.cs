namespace ShopDev.Application.Services
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Models;
    using ShopDev.Application.Mapper;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Exceptions;
    using ShopDev.Application.Shared;
    using ShopDev.Application.Utils;
    using Amazon.Runtime;
    using System.Net.Http.Headers;

    public class UserService : IUserService
    {
        private readonly ICacheService _cache;
        private readonly IUserBaseService _userBaseService;
        private readonly IUserInfoService _userInfoService;
        private readonly IUserRoleService _userRoleService;
        private readonly IUserVerifyService _userVerifyService;
        private readonly ICustomerService _customerService;
        private readonly IAddressService _addressService;
        private readonly IUserTwoFactorService _userTwoFactorService;
        private readonly IUserMenuService _userMenuService;
        private readonly IUserSessionService _userSessionService;
        private readonly IPermissionService _permissionService;
        public UserService(
            ICacheService cache,
            IUserBaseService userBaseService,
            IUserInfoService userInfoService,
            IUserRoleService userRoleService,
            IUserVerifyService userVerifyService,
            ICustomerService customerService,
            IAddressService addressService,
            IUserTwoFactorService userTwoFactorService,
            IUserMenuService userMenuService,
            IUserSessionService userSessionService,
            IPermissionService permissionService
        )
        {
            _cache = cache;
            _userBaseService = userBaseService;
            _userInfoService = userInfoService;
            _userRoleService = userRoleService;
            _userVerifyService = userVerifyService;
            _customerService = customerService;
            _addressService = addressService;
            _userTwoFactorService = userTwoFactorService;
            _userMenuService = userMenuService;
            _userRoleService = userRoleService;
            _userSessionService = userSessionService;
            _permissionService = permissionService;
        }
        // User Verify Service Methods
        public async Task<UserVerifyRes> GetUserVerifyByIdAsync(long id, CancellationToken ct = default)
        {
            UserVerify? userVerify = await _userVerifyService.GetUserVerifyByIdAsync(id, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("User verify not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            return ToUserVerifyResMapper.toUserVerifyResMapper(userVerify);
        }
        public async Task<UserVerifyRes> GetUserVerifyKeyAsync(string verifyKey, CancellationToken ct = default)
        {
            UserVerify? userVerify = await _userVerifyService.GetByVerifyKeyAsync(verifyKey, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("User verify not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            return ToUserVerifyResMapper.toUserVerifyResMapper(userVerify);
        }
        public async Task<PaginationResponse<UserVerifyRes>> GetUserVerifiesByTypeAsync(int verifyType, int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            var userVerifies = await _userVerifyService.GetUserVerifiesByTypeAsync(verifyType, page, limit, sortBy, ct);
            if (userVerifies.Items.Count == 0)
            {
                throw new AppValidationException("User verifies not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            return new PaginationResponse<UserVerifyRes>
            {
                Items = ToUserVerifyResMapper.ToListUserVerifyResMapper(userVerifies.Items),
                TotalItems = userVerifies.TotalItems,
                TotalPages = userVerifies.TotalPages,
                CurrentPage = userVerifies.CurrentPage,
                PageSize = userVerifies.PageSize
            };
        }
        public async Task<PaginationResponse<UserVerifyRes>> GetListUserVerifyAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            var userVerifies = await _userVerifyService.GetListUserVerifyAsync(page, limit, sortBy, ct);
            if (userVerifies.Items.Count == 0)
            {
                throw new AppValidationException("User verifies not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            return new PaginationResponse<UserVerifyRes>
            {
                Items = ToUserVerifyResMapper.ToListUserVerifyResMapper(userVerifies.Items),
                TotalItems = userVerifies.TotalItems,
                TotalPages = userVerifies.TotalPages,
                CurrentPage = userVerifies.CurrentPage,
                PageSize = userVerifies.PageSize
            };
        }
        public async Task<UserVerifyRes> AddUserVerifyAsync(UserVerify userVerify, CancellationToken ct = default)
        {
            userVerify.VerifyKeyHash = await GenerateHash.GenerateHashAsync(userVerify.VerifyKey);
            var addedUserVerify = await _userVerifyService.AddAsync(userVerify, ct);
            return ToUserVerifyResMapper.toUserVerifyResMapper(addedUserVerify);
        }

        public async Task<UserVerifyRes> GetUserVerifyKeyHashAsync(string verifyKeyHash, CancellationToken ct = default)
        {
            var userVerify = await _userVerifyService.GetByVerifyKeyHashAsync(verifyKeyHash, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("User verify not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            return ToUserVerifyResMapper.toUserVerifyResMapper(userVerify);
        }
        public async Task<bool> DeleteUserVerifyAsync(string verifyKey, CancellationToken ct = default)
        {
            var result = await _userVerifyService.DeleteAsync(verifyKey, ct);
            if (!result)
            {
                throw new AppValidationException("User verify not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            return result;
        }
        public async Task<UserVerifyRes> SetIsVerifidUserVerifyAsync(long id, int isVerified, CancellationToken ct = default)
        {
            var userVerify = await _userVerifyService.GetUserVerifyByIdAsync(id, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("User verify not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            userVerify.IsVerified = isVerified;
            userVerify.UpdatedAt = DateTime.UtcNow;
            var updatedUserVerify = await _userVerifyService.UpdateAsync(userVerify, ct);
            return ToUserVerifyResMapper.toUserVerifyResMapper(updatedUserVerify);
        }
        public async Task<UserVerifyRes> SetIsDeletedUserVerifyAsync(long id, int isDeleted, CancellationToken ct = default)
        {
            var userVerify = await _userVerifyService.GetUserVerifyByIdAsync(id, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("User verify not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            userVerify.IsDeleted = isDeleted;
            userVerify.UpdatedAt = DateTime.UtcNow;
            var updatedUserVerify = await _userVerifyService.UpdateAsync(userVerify, ct);
            return ToUserVerifyResMapper.toUserVerifyResMapper(updatedUserVerify);
        }
        public async Task<UserVerifyRes> UpdateUserVerifyAsync(UserVerify userVerify, CancellationToken ct = default)
        {
            var existingUserVerify = await _userVerifyService.GetUserVerifyByIdAsync(userVerify.Id, ct);
            if (existingUserVerify == null)
            {
                throw new AppValidationException("User verify not found!", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (userVerify.VerifyOtp != " ")
                existingUserVerify.VerifyOtp = userVerify.VerifyOtp;
            if (userVerify.VerifyKey != " ")
            {
                existingUserVerify.VerifyKey = userVerify.VerifyKey;
                existingUserVerify.VerifyKeyHash = await GenerateHash.GenerateHashAsync(userVerify.VerifyKey);
            }
            if (userVerify.VerifyType != 0)
                existingUserVerify.VerifyType = userVerify.VerifyType;

            existingUserVerify.UpdatedAt = DateTime.UtcNow;

            Console.WriteLine($"Preparing to update User verify ID: {existingUserVerify.Id}");

            existingUserVerify.UpdatedAt = DateTime.UtcNow;
            var updatedUserVerify = await _userVerifyService.UpdateAsync(existingUserVerify, ct);

            Console.WriteLine($"User verify updated for ID: {existingUserVerify.Id}");
            return ToUserVerifyResMapper.toUserVerifyResMapper(updatedUserVerify);
        }
        // User Info Service Methods
        public async Task<UserInfoResponse> GetUserInfByIdAsync(long id, CancellationToken ct = default)
        {
            var userInfo = await _userInfoService.GetByIdAsync(id, ct);
            if (userInfo == null)
            {
                throw new AppValidationException("User info not found!", AppErrorCode.USER_INFO_NOT_FOUND, 404);
            }
            return ToUserInfoResMapper.ToUserInfoRes(userInfo);
        }
        public async Task<PaginationResponse<UserInfoResponse>> GetListUserInfoAsync(int page, int limit, bool isAuthencation, SortByRequest sortBy, CancellationToken ct = default)
        {
            var result = await _userInfoService.GetListUserInfo(page, limit, isAuthencation, sortBy, ct);
            return new PaginationResponse<UserInfoResponse>
            {
                Items = ToUserInfoResMapper.ToListUserInfoResMapper(result.Items),
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }
        public async Task<UserInfoResponse> GetUserInfoByAccountAsync(string userAccount, CancellationToken ct = default)
        {
            var userInfo = await _userInfoService.GetByAccountAsync(userAccount, ct);
            if (userInfo == null)
            {
                throw new AppValidationException("User info not found!", AppErrorCode.USER_INFO_NOT_FOUND, 404);
            }
            return ToUserInfoResMapper.ToUserInfoRes(userInfo);
        }
        public async Task<UserInfoResponse> CreateUserInfoAsync(UserInfo userInfo, CancellationToken ct = default)
        {
            var createdUserInfo = await _userInfoService.CreateAsync(userInfo, ct);
            return ToUserInfoResMapper.ToUserInfoRes(createdUserInfo);
        }
        public async Task<UserInfoResponse> UpdateUserInfoAsync(UserInfo userInfo, bool isAdmin = false, CancellationToken ct = default)
        {
            UserInfo? existingUserInfo = await _userInfoService.GetByIdAsync(userInfo.Id, ct);
            if (existingUserInfo == null)
            {
                throw new AppValidationException("User info not found!", AppErrorCode.USER_INFO_NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (string.IsNullOrWhiteSpace(userInfo.UserAccount) && isAdmin)
                existingUserInfo.UserAccount = userInfo.UserAccount;
            if (userInfo.UserNickname != " ")
                existingUserInfo.UserNickname = userInfo.UserNickname;
            if (userInfo.UserEmail != " ")
                existingUserInfo.UserEmail = userInfo.UserEmail;
            if (userInfo.UserMobile != " ")
                existingUserInfo.UserMobile = userInfo.UserMobile;
            if (userInfo.UserBirthday != default) // DateTime?
                existingUserInfo.UserBirthday = userInfo.UserBirthday;
            if (userInfo.UserGender != -1)
                existingUserInfo.UserGender = userInfo.UserGender;
            if (userInfo.UserAvatar != " ")
                existingUserInfo.UserAvatar = userInfo.UserAvatar;
            if (userInfo.UserState != -1)
                existingUserInfo.UserState = userInfo.UserState;
            if (userInfo.UserIsAuthentication != userInfo.UserIsAuthentication && isAdmin)
                existingUserInfo.UserIsAuthentication = userInfo.UserIsAuthentication;
            existingUserInfo.UpdatedAt = DateTime.UtcNow;
            var updatedUserInfo = await _userInfoService.UpdateAsync(existingUserInfo, ct);
            return ToUserInfoResMapper.ToUserInfoRes(updatedUserInfo);
        }
        public async Task<bool> DeleteUserInfoAsync(long id, CancellationToken ct = default)
        {
            var result = await _userInfoService.DeleteAsync(id, ct);
            if (!result)
            {
                throw new AppValidationException("Delete User Info Failed", AppErrorCode.BAD_REQUEST, 400);
            }
            return result;
        }
        public async Task<List<UserSearchResponse>> SearchUsersByNicknameAsync(string nickname, int page = 1, int limit = 10, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(nickname))
            {
                return new List<UserSearchResponse>();
            }

            var userInfos = await _userInfoService.SearchByNicknameAsync(nickname.Trim(), page, limit, ct);
            return ToUserSearchResponseMapper.ToUserSearchResponseList(userInfos);
        }
        // User Session Service Methods
        public async Task<UserSessionResponse> GetUserSessionByJtiAsync(string jti, CancellationToken cancellationToken = default)
        {
            var userSession = await _userSessionService.GetByJtiAsync(jti, cancellationToken);
            if (userSession == null)
            {
                throw new AppValidationException("User session not found!", AppErrorCode.USER_SESSION_NOT_FOUND, 404);
            }
            return ToUserSessionResponseMapper.ToUserSessionResponse(userSession);
        }
        public async Task<UserSessionResponse> GetUserSessionByDeviceIdAsync(long userId, string deviceId, CancellationToken cancellationToken = default)
        {
            var userSession = await _userSessionService.GetByDeviceIdAsync(userId, deviceId, cancellationToken);
            if (userSession == null)
            {
                throw new AppValidationException("User session not found!", AppErrorCode.USER_SESSION_NOT_FOUND, 404);
            }
            return ToUserSessionResponseMapper.ToUserSessionResponse(userSession);
        }
        public async Task<List<UserSessionResponse>> GetUserSessionByUserIdAsync(long userId,
            bool isRevoked, DateTime expireAt, CancellationToken cancellationToken = default)
        {
            var userSessions = await _userSessionService.GetByUserIdAsync(userId, isRevoked, expireAt, cancellationToken);
            return ToUserSessionResponseMapper.ToListUserSessionResponse(userSessions);
        }
        public async Task<List<UserSessionResponse>> GetUserSessionsByUserIdAsync(long userId, bool isRevoked, CancellationToken cancellationToken = default)
        {
            var userSessions = await _userSessionService.GetAllByUserIdAsync(userId, isRevoked, cancellationToken);
            return ToUserSessionResponseMapper.ToListUserSessionResponse(userSessions);
        }
        public async Task<PaginationResponse<UserSessionResponse>> GetListUserSessionAsync(
            bool isRevoked,
            int page,
            int limit,
            SortByRequest sortBy,
            CancellationToken cancellationToken = default)
        {
            var userSessions = await _userSessionService.GetListUserSessionAsync(isRevoked, page, limit, sortBy, cancellationToken);
            return new PaginationResponse<UserSessionResponse>
            {
                Items = ToUserSessionResponseMapper.ToListUserSessionResponse(userSessions.Items),
                TotalItems = userSessions.TotalItems,
                TotalPages = userSessions.TotalPages,
                CurrentPage = userSessions.CurrentPage,
                PageSize = userSessions.PageSize
            };
        }
        public async Task<UserSessionResponse> CreateUserSessionAsync(UserSession userSession, CancellationToken cancellationToken = default)
        {
            var createdUserSession = await _userSessionService.CreateAsync(userSession, cancellationToken);
            return ToUserSessionResponseMapper.ToUserSessionResponse(createdUserSession);
        }
        public async Task<UserSessionResponse> UpdateUserSessionAsync(UserSession userSession, CancellationToken cancellationToken = default)
        {
            var existingUserSession = await _userSessionService.GetUserSessionByIdAsync(userSession.Id, cancellationToken);
            if (existingUserSession == null)
            {
                throw new AppValidationException("User session not found!", AppErrorCode.USER_SESSION_NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (userSession.DeviceId != " ")
                existingUserSession.DeviceId = userSession.DeviceId;
            if (userSession.IpAddress != " ")
                existingUserSession.IpAddress = userSession.IpAddress;
            if (userSession.RefreshToken != " ")
                existingUserSession.RefreshToken = userSession.RefreshToken;
            if (userSession.Jti != " ")
                existingUserSession.Jti = userSession.Jti;
            // DateTime is non-nullable; compare against default(DateTime)
            if (userSession.ExpireAt != default)
                existingUserSession.ExpireAt = userSession.ExpireAt;
            if (userSession.IsRevoked != existingUserSession.IsRevoked)
                existingUserSession.IsRevoked = userSession.IsRevoked;
            var updatedUserSession = await _userSessionService.UpdateAsync(existingUserSession, cancellationToken);
            return ToUserSessionResponseMapper.ToUserSessionResponse(updatedUserSession);
        }
        public async Task<bool> LogoutUserSessionAsync(long userId, string deviceId, CancellationToken cancellationToken = default)
        {
            var result = await _userSessionService.LogoutAsync(userId, deviceId, cancellationToken);
            if (!result)
            {
                throw new AppValidationException("User session not found!", AppErrorCode.USER_SESSION_NOT_FOUND, 404);
            }
            return result;
        }
        public async Task<bool> DeleteUserSessionAsync(long id, CancellationToken cancellationToken = default)
        {
            var result = await _userSessionService.DeleteUserSessionAsync(id, cancellationToken);
            if (!result)
            {
                throw new AppValidationException("Delete user session failed!", AppErrorCode.BAD_REQUEST, 400);
            }
            return result;
        }
        // User Role Service Methods
        public async Task<UserRoleResponse> GetUserRoleByIdAsync(long id, CancellationToken cancellation = default)
        {
            var userRole = await _userRoleService.GetByIdAsync(id, cancellation);
            if (userRole == null)
            {
                throw new AppValidationException("User role not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserRoleResponseMapper.ToUserRoleResponse(userRole);
        }
        public async Task<UserRoleResponse> GetUserRoleByNameAsync(string roleName, CancellationToken cancellation = default)
        {
            var userRole = await _userRoleService.GetByNameAsync(roleName, cancellation);
            if (userRole == null)
            {
                throw new AppValidationException("User role not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserRoleResponseMapper.ToUserRoleResponse(userRole);
        }
        public async Task<List<UserRoleResponse>> GetUserRoleByUserCreatedAsync(long userCreated, SortByRequest sortBy, CancellationToken cancellation = default)
        {
            var userRoles = await _userRoleService.GetByUserCreated(userCreated, sortBy, cancellation);
            return ToUserRoleResponseMapper.ToUserRoleResponseList(userRoles);
        }
        public async Task<List<UserRoleResponse>> GetAllUserRoleAsync(SortByRequest sortBy, CancellationToken cancellation = default)
        {
            var userRoles = await _userRoleService.GetAllAsync(sortBy, cancellation);
            return ToUserRoleResponseMapper.ToUserRoleResponseList(userRoles);
        }
        public async Task<List<UserRoleResponse>> GetListUserRoleByIdsAsync(List<long> ids, SortByRequest sortBy, CancellationToken cancellation = default)
        {

            var userRoles = await _userRoleService.GetByIdsAsync(ids, sortBy, cancellation);
            return ToUserRoleResponseMapper.ToUserRoleResponseList(userRoles);
        }
        public async Task<UserRoleResponse> AddUserRoleAsync(UserRole entity, CancellationToken cancellation = default)
        {
            var existingRole = await _userRoleService.GetByNameAsync(entity.RoleName, cancellation);
            if (existingRole != null)
            {
                throw new AppValidationException("User role already exists!", AppErrorCode.CONFLICT_ERROR, 409);
            }
            var addedUserRole = await _userRoleService.AddAsync(entity, cancellation);
            return ToUserRoleResponseMapper.ToUserRoleResponse(addedUserRole);
        }
        public async Task<UserRoleResponse> UpdateUserRoleAsync(UserRole entity, CancellationToken cancellation = default)
        {
            var existingUserRole = await _userRoleService.GetByIdAsync(entity.Id, cancellation);
            if (existingUserRole == null)
            {
                throw new AppValidationException("User role not found!", AppErrorCode.NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (entity.RoleName != " ")
                existingUserRole.RoleName = entity.RoleName;
            if (entity.RoleDescription != " ")
                existingUserRole.RoleDescription = entity.RoleDescription;
            existingUserRole.UpdatedAt = DateTime.UtcNow;
            return ToUserRoleResponseMapper.ToUserRoleResponse(await _userRoleService.UpdateAsync(existingUserRole, cancellation));
        }
        public async Task<bool> DeleteUserRoleAsync(long id, CancellationToken cancellation = default)
        {
            var result = await _userRoleService.DeleteAsync(id, cancellation);
            if (!result)
            {
                throw new AppValidationException("Delete user role failed!", AppErrorCode.BAD_REQUEST, 400);
            }
            return result;
        }
        // User Base Service Methods
        public async Task<UserBaseResponse> GetUserBaseByIdAsync(long id, CancellationToken ct = default)
        {
            var userBase = await _userBaseService.GetByIdAsync(id, ct);
            if (userBase == null)
            {
                throw new AppValidationException("User base not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserBaseResponseMapper.ToUserBaseResponse(userBase);
        }
        public async Task<UserBaseResponse> GetUserBaseByUserAcctAsync(string userAcct, CancellationToken ct = default)
        {
            var userBase = await _userBaseService.GetByUserAcctAsync(userAcct, ct);
            if (userBase == null)
            {
                throw new AppValidationException("User base not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserBaseResponseMapper.ToUserBaseResponse(userBase);
        }
        public async Task<List<UserUserRoleResponse>> GetUserRolesByUserIdAsync(long userId, CancellationToken ct = default)
        {
            var userRoles = await _userBaseService.GetUserRolesByUserIdAsync(userId, ct);
            return ToUserUserRoleResponseMapper.ToUserUserRoleResponseList(userRoles);
        }
        public async Task<List<UserUserRole>> GrantRolesAsync(long userId, List<long> ids, CancellationToken ct = default)
        {
            var userRoles = await _userBaseService.GrantRolesAsync(userId, ids, ct);
            return userRoles;
        }
        public async Task<UserBaseResponse> CreateUserBaseWithRolesAsync(UserBase entity, List<string> roleNames, CancellationToken ct = default)
        {
            var createdUserBase = await _userBaseService.CreateWithRoles(entity, roleNames, ct);
            return ToUserBaseResponseMapper.ToUserBaseResponse(createdUserBase);
        }
        public async Task<UserBaseResponse> AddUserBaseAsync(UserBase entity, CancellationToken ct = default)
        {
            var createdUserBase = await _userBaseService.AddAsync(entity, ct);
            return ToUserBaseResponseMapper.ToUserBaseResponse(createdUserBase);
        }
        public async Task<PaginationResponse<UserBaseResponse>> GetAllUserBaseAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct = default)
        {
            var userBases = await _userBaseService.GetAllAsync(page, limit, sortBy, ct);
            return new PaginationResponse<UserBaseResponse>
            {
                Items = ToUserBaseResponseMapper.ToUserBaseResponseList(userBases.Items),
                TotalItems = userBases.TotalItems,
                TotalPages = userBases.TotalPages,
                CurrentPage = userBases.CurrentPage,
                PageSize = userBases.PageSize
            };
        }
        public async Task<UserBaseResponse> UpdateUserBaseAsync(UserBase entity, CancellationToken ct = default)
        {
            var existingUserBase = await _userBaseService.GetByIdAsync(entity.Id, ct);
            if (existingUserBase == null)
            {
                throw new AppValidationException("User base not found!", AppErrorCode.NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (entity.UserAccount != " ")
                existingUserBase.UserAccount = entity.UserAccount;
            if (entity.UserPassword != " ")
                existingUserBase.UserPassword = entity.UserPassword;
            existingUserBase.UpdatedAt = DateTime.UtcNow;
            var updatedUserBase = await _userBaseService.UpdateAsync(existingUserBase, ct);
            return ToUserBaseResponseMapper.ToUserBaseResponse(updatedUserBase);
        }
        public async Task<bool> DeleteUserBaseAsync(long id, CancellationToken ct = default)
        {
            var result = await _userBaseService.DeleteAsync(id, ct);
            if (!result)
            {
                throw new AppValidationException("Delete user base failed!", AppErrorCode.BAD_REQUEST, 400);
            }
            return result;
        }
        // User Menu Service Methods

        public async Task<UserMenuResponse> GetUserMenuByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var userMenu = await _userMenuService.GetByIdAsync(id, cancellationToken);
            if (userMenu == null)
            {
                throw new AppValidationException("User menu not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserMenuResponseMapper.ToUserMenuResponse(userMenu);
        }
        public async Task<UserMenuResponse> GetUserMenuByMenuNameAsync(string menuName, CancellationToken cancellationToken = default)
        {
            var userMenu = await _userMenuService.GetByMenuNameAsync(menuName, cancellationToken);
            if (userMenu == null)
            {
                throw new AppValidationException("User menu not found!", AppErrorCode.NOT_FOUND,
                    404);
            }
            return ToUserMenuResponseMapper.ToUserMenuResponse(userMenu);
        }
        public async Task<UserMenuResponse> GetUserMenuByMenuPidAsync(string menuPid, CancellationToken cancellationToken = default)
        {
            var userMenu = await _userMenuService.GetByMenuPidAsync(menuPid, cancellationToken);
            if (userMenu == null)
            {
                throw new AppValidationException("User menu not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserMenuResponseMapper.ToUserMenuResponse(userMenu);
        }
        public async Task<UserMenuResponse> GetUserMenuByMenuPrefixAsync(string menuPrefix, CancellationToken cancellationToken = default)
        {
            var userMenu = await _userMenuService.GetByMenuPrefixAsync(menuPrefix, cancellationToken);
            if (userMenu == null)
            {
                throw new AppValidationException("User menu not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserMenuResponseMapper.ToUserMenuResponse(userMenu);
        }
        public async Task<PaginationResponse<UserMenuResponse>> GetUserMenuByUserCreatedAsync(long userCreated, int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var userMenus = await _userMenuService.GetByUserCreatedAsync(userCreated, page, limit, sortBy, cancellationToken);
            return new PaginationResponse<UserMenuResponse>
            {
                Items = ToUserMenuResponseMapper.ToListUserMenuResponse(userMenus.Items),
                TotalItems = userMenus.TotalItems,
                TotalPages = userMenus.TotalPages,
                CurrentPage = userMenus.CurrentPage,
                PageSize = userMenus.PageSize
            };
        }
        public async Task<PaginationResponse<UserMenuResponse>> GetAllUserMenusAsync(int page, int limit, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var userMenus = await _userMenuService.GetAllAsync(page, limit, sortBy, cancellationToken);
            return new PaginationResponse<UserMenuResponse>
            {
                Items = ToUserMenuResponseMapper.ToListUserMenuResponse(userMenus.Items),
                TotalItems = userMenus.TotalItems,
                TotalPages = userMenus.TotalPages,
                CurrentPage = userMenus.CurrentPage,
                PageSize = userMenus.PageSize
            };
        }
        public async Task<UserMenuResponse> AddUserMenuAsync(UserMenu userMenu, CancellationToken ct = default)
        {
            var createdUserMenu = await _userMenuService.AddAsync(userMenu, ct);
            return ToUserMenuResponseMapper.ToUserMenuResponse(createdUserMenu);
        }
        public async Task<UserMenuResponse> UpdateUserMenuAsync(UserMenu userMenu, CancellationToken ct = default)
        {
            var existingUserMenu = await _userMenuService.GetByIdAsync(userMenu.Id, ct);
            if (existingUserMenu == null)
            {
                throw new AppValidationException("User menu not found!", AppErrorCode.NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (userMenu.MenuName != " ")
                existingUserMenu.MenuName = userMenu.MenuName;
            if (userMenu.MenuPid != " ")
                existingUserMenu.MenuPid = userMenu.MenuPid;
            if (userMenu.MenuPrefix != " ")
                existingUserMenu.MenuPrefix = userMenu.MenuPrefix;
            if (userMenu.MenuUrl != " ")
                existingUserMenu.MenuUrl = userMenu.MenuUrl;
            if (userMenu.UserCreated != 0)
                existingUserMenu.UserCreated = userMenu.UserCreated;
            var updatedUserMenu = await _userMenuService.UpdateAsync(existingUserMenu, ct);
            return ToUserMenuResponseMapper.ToUserMenuResponse(updatedUserMenu);
        }
        public async Task<bool> DeleteUserMenuAsync(long id, CancellationToken ct = default)
        {
            var result = await _userMenuService.DeleteAsync(id, ct);
            return result;
        }

        // Customer Service Methods
        public async Task<CustomerResponse> GetCustomerByIdAsync(long id, CancellationToken ct = default)
        {
            var customer = await _customerService.GetByIdAsync(id, ct);
            if (customer == null)
            {
                throw new AppValidationException("Customer not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToCustomerResponseMapper.ToCustomerResponse(customer);
        }
        public async Task<CustomerResponse> GetCustomerByUserIdAsync(long userId, CancellationToken ct = default)
        {
            var customer = await _customerService.GetByUserIdAsync(userId, ct);
            if (customer == null)
            {
                throw new AppValidationException("Customer not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToCustomerResponseMapper.ToCustomerResponse(customer);
        }
        public async Task<CustomerResponse> GetCustomerByPhoneNumberAsync(string phoneNumber, CancellationToken ct = default)
        {
            var customer = await _customerService.GetByPhoneNumberAsync(phoneNumber, ct);
            if (customer == null)
            {
                throw new AppValidationException("Customer not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToCustomerResponseMapper.ToCustomerResponse(customer);
        }
        public async Task<CustomerResponse> GetCustomerByEmailAsync(string email, CancellationToken ct = default)
        {
            var customer = await _customerService.GetByEmailAsync(email, ct);
            if (customer == null)
            {
                throw new AppValidationException("Customer not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToCustomerResponseMapper.ToCustomerResponse(customer);
        }
        public async Task<PaginationResponse<CustomerResponse>> GetAllCustomersAsync(int page, int limit, SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken ct = default)
        {
            var result = await _customerService.GetAllAsync(page, limit, sortBy, searchBies, ct);
            return new PaginationResponse<CustomerResponse>
            {
                Items = ToCustomerResponseMapper.ToListCustomerResponse(result.Items),
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }
        public async Task<CustomerResponse> AddCustomerAsync(Customer customer, CancellationToken ct = default)
        {
            var createdCustomer = await _customerService.AddAsync(customer, ct);
            return ToCustomerResponseMapper.ToCustomerResponse(createdCustomer);
        }
        public async Task<CustomerResponse> UpdateCustomerAsync(Customer customer, CancellationToken ct = default)
        {
            var existingCustomer = await _customerService.GetByIdAsync(customer.Id, ct);
            if (existingCustomer == null)
            {
                throw new AppValidationException("Customer not found!", AppErrorCode.NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (customer.UserId != 0)
                existingCustomer.UserId = customer.UserId;
            if (customer.LastName != " ")
                existingCustomer.LastName = customer.LastName;
            if (customer.FirstName != " ")
                existingCustomer.FirstName = customer.FirstName;
            if (customer.Email != " ")
                existingCustomer.Email = customer.Email;
            if (customer.PhoneNumber != " ")
                existingCustomer.PhoneNumber = customer.PhoneNumber;
            if (customer.Address != " ")
                existingCustomer.Address = customer.Address;
            var updatedCustomer = await _customerService.UpdateAsync(existingCustomer, ct);
            return ToCustomerResponseMapper.ToCustomerResponse(updatedCustomer);
        }
        public async Task<bool> DeleteCustomerAsync(long id, CancellationToken ct = default)
        {
            var result = await _customerService.DeleteAsync(id, ct);
            if (!result)
            {
                throw new AppValidationException("Delete customer failed!", AppErrorCode.BAD_REQUEST, 400);
            }
            return result;
        }
        // Address Service Methods
        public async Task<AddressResponse> GetAddressByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var address = await _addressService.GetByIdAsync(id, cancellationToken);
            if (address == null)
            {
                throw new AppValidationException("Address not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToAddressResponseMapper.ToAddressResponse(address);
        }
        public async Task<List<AddressResponse>> GetAddressByUserIdAsync(long userId, SortByRequest sortBy, CancellationToken cancellationToken = default)
        {
            var addresses = await _addressService.GetByUserIdAsync(userId, sortBy, cancellationToken);
            if (addresses == null)
            {
                throw new AppValidationException("Address not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToAddressResponseMapper.ToListAddressResponse(addresses);
        }
        public async Task<PaginationResponse<AddressResponse>> GetAllAddressAsync(int page, int limit,
            SortByRequest sortBy, SearchByRequest[] searchBies, CancellationToken cancellationToken = default)
        {
            var result = await _addressService.GetAllAsync(page, limit, sortBy, searchBies, cancellationToken);
            return new PaginationResponse<AddressResponse>
            {
                Items = ToAddressResponseMapper.ToListAddressResponse(result.Items),
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }
        public async Task<AddressResponse> AddAddressAsync(Address address, CancellationToken ct = default)
        {
            var createdAddress = await _addressService.AddAsync(address, ct);
            return ToAddressResponseMapper.ToAddressResponse(createdAddress);
        }
        public async Task<AddressResponse> UpdateAddressAsync(Address address, CancellationToken ct = default)
        {
            var existingAddress = await _addressService.GetByIdAsync(address.Id, ct);
            if (existingAddress == null)
            {
                throw new AppValidationException("Address not found!", AppErrorCode.NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (address.UserId != 0)
                existingAddress.UserId = address.UserId;
            if (!string.IsNullOrWhiteSpace(address.Street))
                existingAddress.Street = address.Street;
            if (!string.IsNullOrWhiteSpace(address.Ward))
                existingAddress.Ward = address.Ward;
            if (!string.IsNullOrWhiteSpace(address.District))
                existingAddress.District = address.District;
            if (!string.IsNullOrWhiteSpace(address.City))
                existingAddress.City = address.City;
            if (!string.IsNullOrWhiteSpace(address.Country))
                existingAddress.Country = address.Country;
            if (!string.IsNullOrWhiteSpace(address.PostalCode))
                existingAddress.PostalCode = address.PostalCode;
            var updatedAddress = await _addressService.UpdateAsync(existingAddress, ct);
            return ToAddressResponseMapper.ToAddressResponse(updatedAddress);
        }
        public async Task<bool> DeleteAddressAsync(long id, CancellationToken ct)
        {
            var result = await _addressService.DeleteAsync(id, ct);
            if (!result)
            {
                throw new AppValidationException("Delete address failed!", AppErrorCode.BAD_REQUEST, 400);
            }
            return result;
        }
        // User Two Factor Auth Service Methods
        public async Task<UserTwoFactorResponse> GetUserTwoFactorByIdAsync(long id, CancellationToken ct = default)
        {
            var userTwoFactorAuth = await _userTwoFactorService.GetByIdAsync(id, ct);
            if (userTwoFactorAuth == null)
            {
                throw new AppValidationException("User two factor auth not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserTwoFactorResponseMapper.ToUserTwoFactorResponse(userTwoFactorAuth);
        }
        public async Task<UserTwoFactorResponse> GetUserTwoFactorByUserIdAsync(long userId, CancellationToken ct = default)
        {
            var userTwoFactorAuth = await _userTwoFactorService.GetByUserIdAsync(userId, ct);
            if (userTwoFactorAuth == null)
            {
                throw new AppValidationException("User two factor auth not found!", AppErrorCode.NOT_FOUND, 404);
            }
            return ToUserTwoFactorResponseMapper.ToUserTwoFactorResponse(userTwoFactorAuth);
        }
        public async Task<PaginationResponse<UserTwoFactorResponse>> GetAllUserTwoFactorsAsync(int page, int limit, SortByRequest sortBy, CancellationToken ct)
        {
            var result = await _userTwoFactorService.GetAllAsync(page, limit, sortBy, ct);
            return new PaginationResponse<UserTwoFactorResponse>
            {
                Items = ToUserTwoFactorResponseMapper.ToUserTwoFactorResponseList(result.Items),
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages,
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize
            };
        }
        public async Task<UserTwoFactorResponse> AddUserTwoFactorAsync(UserTwoFactor entity, CancellationToken ct = default)
        {
            var createdUserTwoFactorAuth = await _userTwoFactorService.AddAsync(entity, ct);
            return ToUserTwoFactorResponseMapper.ToUserTwoFactorResponse(createdUserTwoFactorAuth);
        }
        public async Task<UserTwoFactorResponse> UpdateUserTwoFactorAsync(UserTwoFactor entity, CancellationToken ct = default)
        {
            var existingUserTwoFactorAuth = await _userTwoFactorService.GetByIdAsync(entity.Id, ct);
            if (existingUserTwoFactorAuth == null)
            {
                throw new AppValidationException("User two factor auth not found!", AppErrorCode.NOT_FOUND, 404);
            }
            // Merge chỉ trường khác null
            if (entity.UserId != 0)
                existingUserTwoFactorAuth.UserId = entity.UserId;
            if (entity.TwoFactorAuthType != -1)
                existingUserTwoFactorAuth.TwoFactorAuthType = entity.TwoFactorAuthType;
            if (entity.TwoFactorAuthSecret != " ")
                existingUserTwoFactorAuth.TwoFactorAuthSecret = entity.TwoFactorAuthSecret;
            if (entity.TwoFactorPhone != " ")
                existingUserTwoFactorAuth.TwoFactorPhone = entity.TwoFactorPhone;
            if (entity.TwoFactorEmail != " ")
                existingUserTwoFactorAuth.TwoFactorEmail = entity.TwoFactorEmail;
            if (entity.TwoFactorIsActive != -1)
                existingUserTwoFactorAuth.TwoFactorIsActive = entity.TwoFactorIsActive;
            var updatedUserTwoFactorAuth = await _userTwoFactorService.UpdateAsync(existingUserTwoFactorAuth, ct);
            return ToUserTwoFactorResponseMapper.ToUserTwoFactorResponse(updatedUserTwoFactorAuth);
        }
        public async Task<bool> DeleteUserTwoFactorAsync(long id, CancellationToken ct = default)
        {
            var result = await _userTwoFactorService.DeleteAsync(id, ct);
            if (!result)
            {
                throw new AppValidationException("Delete user two factor auth failed!", AppErrorCode.BAD_REQUEST, 400);
            }
            return result;
        }
        // permission service methods
        public async Task<bool> HasPermissionAsync(long userId, string permissionCode, CancellationToken ct = default)
        {
            var hasPermission = await _permissionService.HasPermissionAsync(userId, permissionCode, ct);
            return hasPermission;

        }
        public async Task<List<string>> GetUserPermissionsAsync(long userId, CancellationToken ct = default)
        {
            var permissions = await _permissionService.GetUserPermissionsAsync(userId, ct);
            return permissions;
        }
        public async Task<List<string>> GetRolePermissionsAsync(string roleName, CancellationToken ct = default)
        {
            var permissions = await _permissionService.GetRolePermissionsAsync(roleName, ct);
            return permissions;
        }
        public async Task AssignPermissionToRoleAsync(long roleId, long permissionId, long granted, CancellationToken ct = default)
        {
            await _permissionService.AssignPermissionToRoleAsync(roleId, permissionId, granted, ct);
        }
        public async Task RemovePermissionFromRoleAsync(long roleId, long permissionId, CancellationToken ct = default)
        {
            await _permissionService.RemovePermissionFromRoleAsync(roleId, permissionId, ct);
        }
    }
}
