namespace ShopDev.Api.Controllers.Admin
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;
    using ShopDev.Application.Interfaces;
    using ShopDev.Application.Services;
    using ShopDev.Application.Models;
    using ShopDev.Api.DTOs;
    using Microsoft.Extensions.Logging;
    using ShopDev.Application.Shared;
    using ShopDev.Domain.Entities;
    using ShopDev.Application.Exceptions;
    using System.Net.WebSockets;
    using ShopDev.Api.Controllers;

    [ApiController]
    [Route("api/v1/admin/users")]
    [Authorize]
    public class UserAdminController : BaseApiController
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserAdminController> _logger;
        public UserAdminController(IUserService userService, ILogger<UserAdminController> logger)
        {
            _userService = userService;
            _logger = logger;
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserVerifyRes, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-verify/get-by-id/{id}")]
        public async Task<IActionResult> GetUserVerifyById([FromRoute] long id)
        {
            var userVerify = await _userService.GetUserVerifyByIdAsync(id);

            var response = new SuccessResponse<UserVerifyRes, UserAdminController>(
                userVerify,
                "User verify fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<UserVerifyRes, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-verify/get-by-key-hash/{verifyKeyHash}")]
        public async Task<IActionResult> GetUserVerifyByKeyHash([FromRoute] string verifyKeyHash)
        {
            var userVerify = await _userService.GetUserVerifyKeyHashAsync(verifyKeyHash);
            var response = new SuccessResponse<UserVerifyRes, UserAdminController>(
                userVerify,
                "User verify fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<UserVerifyRes, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-verify/get-by-key/{verifyKey}")]
        public async Task<IActionResult> GetUserVerifyByKey([FromRoute] string verifyKey)
        {
            var userVerify = await _userService.GetUserVerifyKeyAsync(verifyKey);
            var response = new SuccessResponse<UserVerifyRes, UserAdminController>(
                userVerify,
                "User verify fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY, _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserVerifyRes>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-verify/get-list-user-verify-by-type")]
        public async Task<IActionResult> GetUserVerifyByType(
            [FromQuery] int verifyType,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
        )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var userVerify = await _userService.GetUserVerifiesByTypeAsync(verifyType, page, limit, sort);
            var response = new SuccessResponse<PaginationResponse<UserVerifyRes>, UserAdminController>(
                userVerify,
                "User verifies fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserVerifyRes>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-verify/get-list-user-verify")]
        public async Task<IActionResult> GetListUserVerify(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
        )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var userVerify = await _userService.GetListUserVerifyAsync(page, limit, sort);
            var response = new SuccessResponse<PaginationResponse<UserVerifyRes>, UserAdminController>(
                userVerify,
                "User verifies fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger
            );
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserVerifyRes, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-verify/create-user-verify")]
        public async Task<IActionResult> CreateUserVerify(
            [FromBody] UserVerifyDto userVerifyDto
        )
        {
            var userVerify = new UserVerify();
            userVerify.VerifyKey = userVerifyDto.VerifyKey;
            userVerify.VerifyType = userVerifyDto.VerifyType;
            userVerify.IsVerified = userVerifyDto.IsVerified;
            userVerify.IsDeleted = userVerifyDto.IsDeleted;
            var createdUserVerify = await _userService.AddUserVerifyAsync(userVerify);
            var response = new SuccessResponse<UserVerifyRes, UserAdminController>(
                createdUserVerify,
                "User verify created successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserVerifyRes, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPatch("user-verify/update-user-verify/{id}")]
        public async Task<IActionResult> UpdateUserVerify(
            [FromRoute] long id,
            [FromBody] UpdateUserVerifyDto updateUserVerifyDto
        )
        {
            if (id != updateUserVerifyDto.Id)
            {
                throw new AppValidationException("User verify ID mismatch!", AppErrorCode.USER_VERIFY_ID_MISMATCH, 400);
            }
            var userVerifyEntity = new UserVerify
            {
                Id = updateUserVerifyDto.Id,
                VerifyOtp = updateUserVerifyDto.VerifyOtp ?? " ",
                VerifyKey = updateUserVerifyDto.VerifyKey ?? " ",
                VerifyType = updateUserVerifyDto.VerifyType ?? 0,
            };
            var result = await _userService.UpdateUserVerifyAsync(userVerifyEntity);
            var response = new SuccessResponse<UserVerifyRes, UserAdminController>(
                result,
                "User verify updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserVerifyRes, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPut("user-verify/set-verify/{id}")]
        public async Task<IActionResult> SetUserVerify(
            [FromRoute] long id,
            [FromQuery] int isVerified = 1
        )
        {
            var result = await _userService.SetIsVerifidUserVerifyAsync(id, isVerified);
            var response = new SuccessResponse<UserVerifyRes, UserAdminController>(
                result,
                "User verify set successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserVerifyRes, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPut("user-verify/set-is-deleted/{id}")]
        public async Task<IActionResult> SetIsDeletedUserVerify(
            [FromRoute] long id,
            [FromQuery] int isDeleted = 1
        )
        {
            var result = await _userService.SetIsDeletedUserVerifyAsync(id, isDeleted);
            var response = new SuccessResponse<UserVerifyRes, UserAdminController>(
                result,
                "User verify set deleted successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-verify/delete-user-verify/{verifyKey}")]
        public async Task<IActionResult> DeleteUserVerify(
            [FromRoute] string verifyKey
        )
        {
            await _userService.DeleteUserVerifyAsync(verifyKey);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete success",
                "User verify deleted successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        // User Info Endpoints
        [Authorize(Policy = "RequireShopStaff")]
        [ProducesResponseType(typeof(SuccessResponse<UserInfoResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-info/get-by-id/{id}")]
        public async Task<IActionResult> GetUserInfoByIdAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.GetUserInfByIdAsync(id);
            var response = new SuccessResponse<UserInfoResponse, UserAdminController>(
                result,
                "User info fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopStaff")]
        [ProducesResponseType(typeof(SuccessResponse<UserInfoResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-info/get-by-account/{userAccount}")]
        public async Task<IActionResult> GetUserInfoByAccountAsync(
           [FromRoute] string userAccount
           )
        {
            var result = await _userService.GetUserInfoByAccountAsync(userAccount);
            var response = new SuccessResponse<UserInfoResponse, UserAdminController>(
                result,
                "User info fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopStaff")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserInfoResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-info/get-list-user-info/")]
        public async Task<IActionResult> GetListUserInfo(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] bool isAuthencation = true,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetListUserInfoAsync(page, limit, isAuthencation, sort);
            var response = new SuccessResponse<PaginationResponse<UserInfoResponse>, UserAdminController>(
                result,
                "User info list fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserInfoResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPatch("user-info/update-user-info/{id}")]
        public async Task<IActionResult> UpdateUserInfo(
            [FromRoute] long id,
            [FromBody] UpdateUserInfoDto updateUserInfoDto
            )
        {
            if (id != updateUserInfoDto.Id)
            {
                throw new AppValidationException("User info ID mismatch!", AppErrorCode.USER_INFO_ID_MISMATCH, 400);
            }
            var userEntity = new UserInfo
            {
                Id = updateUserInfoDto.Id,

                UserAccount = updateUserInfoDto.UserAccount ?? " ",
                UserNickname = updateUserInfoDto.UserNickname ?? " ",
                UserAvatar = updateUserInfoDto.UserAvatar ?? " ",
                UserState = updateUserInfoDto.UserState ?? -1,
                UserGender = updateUserInfoDto.UserGender ?? -1,
                UserMobile = updateUserInfoDto.UserMobile ?? " ",
                UserBirthday = updateUserInfoDto.UserBirthday ?? default,
                UserEmail = updateUserInfoDto.UserEmail ?? " ",
                UserIsAuthentication = updateUserInfoDto.UserIsAuthentication,
            };
            var result = await _userService.UpdateUserInfoAsync(userEntity, true);
            var response = new SuccessResponse<UserInfoResponse, UserAdminController>(
                result,
                "User info updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<UserInfoResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-info/create-user-info")]
        public async Task<IActionResult> CreateUserInfoAsync(
            [FromBody] UserInfoDto userInfoDto
        )
        {
            UserInfo userInfo = new UserInfo();
            userInfo.UserAccount = userInfoDto.UserAccount;
            userInfo.UserNickname = userInfoDto.UserNickname;
            userInfo.UserAvatar = userInfoDto.UserAvatar;
            userInfo.UserState = userInfoDto.UserState;
            userInfo.UserGender = userInfoDto.UserGender;
            userInfo.UserEmail = userInfoDto.UserEmail;
            userInfo.UserMobile = userInfoDto.UserMobile;
            userInfo.UserBirthday = userInfoDto.UserBirthday;
            userInfo.UserIsAuthentication = userInfoDto.UserIsAuthentication;
            var createUserInfo = await _userService.CreateUserInfoAsync(userInfo);
            var response = new SuccessResponse<UserInfoResponse, UserAdminController>(
               createUserInfo,
               "User info created successfully",
               (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
               _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-info/delete-by-id/{id}")]
        public async Task<IActionResult> DeleteUserInfoAsync(
            [FromRoute] long id
        )
        {
            await _userService.DeleteUserInfoAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete success",
                "Delete user info successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY, _logger);
            return Ok(response);
        }
        // User Session Endpoints
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserSessionResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-session/get-by-jti/{jti}")]
        public async Task<IActionResult> GetUserSessionByJtiAsync(
            [FromRoute] string jti
            )
        {
            var result = await _userService.GetUserSessionByJtiAsync(jti);
            var response = new SuccessResponse<UserSessionResponse, UserAdminController>(
                result,
                "User session fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserSessionResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-session/get-by-device/{userId}/{deviceId}")]
        public async Task<IActionResult> GetUserSessionByDeviceIdAsync(
            [FromRoute] long userId,
            [FromRoute] string deviceId
            )
        {
            var result = await _userService.GetUserSessionByDeviceIdAsync(userId, deviceId);
            var response = new SuccessResponse<UserSessionResponse, UserAdminController>(
                result,
                "User session fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserSessionResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-session/get-by-user-id-and-expire-date/{userId}")]
        public async Task<IActionResult> GetUserSessionByUserIdAndExpireDateAsync(
            [FromRoute] long userId,
            [FromQuery] bool isRevoked,
            [FromQuery] DateTime expireAt
            )
        {
            var result = await _userService.GetUserSessionByUserIdAsync(userId, isRevoked, expireAt);
            var response = new SuccessResponse<List<UserSessionResponse>, UserAdminController>(
                result,
                "User sessions fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserSessionResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-session/get-by-user-id/{userId}")]
        public async Task<IActionResult> GetUserSessionsByUserIdAsync(
            [FromRoute] long userId,
            [FromQuery] bool isRevoked
            )
        {
            var result = await _userService.GetUserSessionsByUserIdAsync(userId, isRevoked);
            var response = new SuccessResponse<List<UserSessionResponse>, UserAdminController>(
                result,
                "User sessions fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserSessionResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-session/get-list-user-session/")]
        public async Task<IActionResult> GetListUserSessionAsync(
            [FromQuery] bool isRevoked,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetListUserSessionAsync(isRevoked, page, limit, sort);
            var response = new SuccessResponse<PaginationResponse<UserSessionResponse>, UserAdminController>(
                result,
                "User session list fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserSessionResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-session/create-user-session")]
        public async Task<IActionResult> CreateUserSessionAsync(
            [FromBody] UserSessionDto userSessionDto
            )
        {
            UserSession userSession = new UserSession();
            userSession.UserId = userSessionDto.UserId;
            userSession.DeviceId = userSessionDto.DeviceId;
            userSession.RefreshToken = userSessionDto.RefreshToken;
            userSession.Jti = userSessionDto.Jti;
            userSession.IpAddress = userSessionDto.IpAddress;
            userSession.IsRevoked = userSessionDto.IsRevoked;
            userSession.ExpireAt = userSessionDto.ExpireAt;
            var createUserSession = await _userService.CreateUserSessionAsync(userSession);
            var response = new SuccessResponse<UserSessionResponse, UserAdminController>(
               createUserSession,
               "User session created successfully",
               (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
               _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserSessionResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPut("user-session/update-user-session/{id}")]
        public async Task<IActionResult> UpdateUserSessionAsync(
            [FromRoute] long id,
            [FromBody] UpdateUserSessionDto updateUserSessionDto
            )
        {
            if (id != updateUserSessionDto.Id)
            {
                throw new AppValidationException("User session ID mismatch!", AppErrorCode.USER_SESSION_ID_MISMATCH, 400);
            }
            var userSessionEntity = new UserSession
            {
                Id = updateUserSessionDto.Id,
                DeviceId = updateUserSessionDto.DeviceId ?? " ",
                RefreshToken = updateUserSessionDto.RefreshToken ?? " ",
                Jti = updateUserSessionDto.Jti ?? " ",
                IpAddress = updateUserSessionDto.IpAddress ?? " ",
                IsRevoked = updateUserSessionDto.IsRevoked,
                ExpireAt = updateUserSessionDto.ExpireAt ?? default,
            };
            var result = await _userService.UpdateUserSessionAsync(userSessionEntity);
            var response = new SuccessResponse<UserSessionResponse, UserAdminController>(
                result,
                "User session updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-session/delete-user-session/{id}")]
        public async Task<IActionResult> DeleteUserSessionAsync(
            [FromRoute] long id
            )
        {
            await _userService.DeleteUserSessionAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete success",
                "Delete user session successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-session/logout-user-session/{userId}/{deviceId}")]
        public async Task<IActionResult> LogoutUserSessionsByUserIdAsync(
            [FromRoute] long userId,
            [FromRoute] string deviceId
        )
        {
            await _userService.LogoutUserSessionAsync(userId, deviceId);
            Response.Cookies.Delete("refresh_token");
            var response = new SuccessResponse<string, UserAdminController>(
                "Logout success",
                "Logout user sessions successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        // User Role Controller
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<UserRoleResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-role/get-by-id/{id}")]
        public async Task<IActionResult> GetUserRoleByIdAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.GetUserRoleByIdAsync(id);
            var response = new SuccessResponse<UserRoleResponse, UserAdminController>(
                result,
                "User role fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<UserRoleResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-role/get-by-role-name/{roleName}")]
        public async Task<IActionResult> GetUserRoleByRoleNameAsync(
            [FromRoute] string roleName
            )
        {
            var result = await _userService.GetUserRoleByNameAsync(roleName);
            var response = new SuccessResponse<UserRoleResponse, UserAdminController>(
                result,
                "User roles fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserRoleResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-role/get-list-user-role-by-ids/")]
        public async Task<IActionResult> GetListUserRolesByIdsAsync(
            [FromQuery] List<long> ids,
            [FromQuery] string? Field = "CreatedAt",
            [FromQuery] string? Order = "desc"
        )
        {
            var sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetListUserRoleByIdsAsync(ids, sort);
            var response = new SuccessResponse<List<UserRoleResponse>, UserAdminController>(
                result,
                "User roles list fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserRoleResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-role/get-list-user-role/")]
        public async Task<IActionResult> GetListUserRolesAsync(
            [FromQuery] string? Field = "CreatedAt",
            [FromQuery] string? Order = "desc"
        )
        {
            var sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetAllUserRoleAsync(sort);
            var response = new SuccessResponse<List<UserRoleResponse>, UserAdminController>(
                result,
                "User roles list fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserRoleResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-role/get-by-user-created/{userId}   ")]
        public async Task<IActionResult> GetUserRolesByUserCreatedAsync(
            [FromRoute] long userId,
            [FromQuery] string? Field = "CreatedAt",
            [FromQuery] string? Order = "desc"
        )
        {
            var sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetUserRoleByUserCreatedAsync(userId, sort);
            var response = new SuccessResponse<List<UserRoleResponse>, UserAdminController>(
                result,
                "User roles list fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserRoleResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-role/create-user-role")]
        public async Task<IActionResult> CreateUserRoleAsync(
            [FromBody] UserRoleDto userRoleDto
            )
        {
            UserRole userRole = new UserRole();
            userRole.RoleName = userRoleDto.RoleName;
            userRole.RoleDescription = userRoleDto.RoleDescription;
            userRole.UserCreated = userRoleDto.UserCreated;
            var createUserRole = await _userService.AddUserRoleAsync(userRole);
            var response = new SuccessResponse<UserRoleResponse, UserAdminController>(
               createUserRole,
               "User role created successfully",
               (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
               _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserRoleResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPatch("user-role/update-user-role/{id}")]
        public async Task<IActionResult> UpdateUserRoleAsync(
            [FromRoute] long id,
            [FromBody] UpdateUserRoleDto updateUserRoleDto
            )
        {
            if (id != updateUserRoleDto.Id)
            {
                throw new AppValidationException("User role ID mismatch!", AppErrorCode.USER_ROLE_ID_MISMATCH, 400);
            }
            var userRoleEntity = new UserRole
            {
                Id = updateUserRoleDto.Id,
                RoleName = updateUserRoleDto.RoleName ?? " ",
                RoleDescription = updateUserRoleDto.RoleDescription ?? " ",
            };
            var result = await _userService.UpdateUserRoleAsync(userRoleEntity);
            var response = new SuccessResponse<UserRoleResponse, UserAdminController>(
                result,
                "User role updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-role/delete-user-role/{id}")]
        public async Task<IActionResult> DeleteUserRoleAsync(
            [FromRoute] long id
            )
        {
            await _userService.DeleteUserRoleAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete success",
                "Delete user role successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        // User Base Endpoints

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserBaseResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-base/get-by-id/{id}")]
        public async Task<IActionResult> GetUserBaseByIdAsync(
            [FromRoute] long id
             )
        {
            var result = await _userService.GetUserBaseByIdAsync(id);
            var response = new SuccessResponse<UserBaseResponse, UserAdminController>(
                result,
                "User base fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserBaseResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-base/get-by-account/{userAccount}")]
        public async Task<IActionResult> GetUserBaseByAccountAsync(
         [FromRoute] string userAccount
            )
        {
            var result = await _userService.GetUserBaseByUserAcctAsync(userAccount);
            var response = new SuccessResponse<UserBaseResponse, UserAdminController>(
                 result,
                "User base fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                  _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserBaseResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-base/get-list-user-base/")]
        public async Task<IActionResult> GetAllUserBaseAsync(
             [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetAllUserBaseAsync(page, limit, sort);
            var response = new SuccessResponse<PaginationResponse<UserBaseResponse>, UserAdminController>(
                result,
                "User base list fetched successfully",
                  (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserUserRoleResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-base/get-user-roles/{userId}")]
        public async Task<IActionResult> GetUserRolesByUserIdAsync(
            [FromRoute] long userId
        )
        {
            var result = await _userService.GetUserRolesByUserIdAsync(userId);
            var response = new SuccessResponse<List<UserUserRoleResponse>, UserAdminController>(
                result,
                "User roles fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserBaseResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-base/create-user-base")]
        public async Task<IActionResult> CreateUserBaseAsync(
            [FromBody] UserBaseDto userBaseDto
        )
        {
            UserBase userBase = new UserBase
            {
                UserAccount = userBaseDto.UserAccount,
                UserPassword = userBaseDto.Password,
                IsTwoFactorEnabled = userBaseDto.IsTwoFactorEnabled ?? 0
            };
            var result = await _userService.AddUserBaseAsync(userBase);
            var response = new SuccessResponse<UserBaseResponse, UserAdminController>(
                result,
                "User base created successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserBaseResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-base/create-user-base-with-roles")]
        public async Task<IActionResult> CreateUserBaseWithRolesAsync(
            [FromBody] UserBaseWithRolesDto userBaseDto
        )
        {
            UserBase userBase = new UserBase
            {
                UserAccount = userBaseDto.UserAccount,
                UserPassword = userBaseDto.Password,
                IsTwoFactorEnabled = userBaseDto.IsTwoFactorEnabled ?? 0
            };
            var result = await _userService.CreateUserBaseWithRolesAsync(userBase, userBaseDto.RoleNames);
            var response = new SuccessResponse<UserBaseResponse, UserAdminController>(
                result,
                "User base created with roles successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserUserRole>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-base/grant-roles/{userId}")]
        public async Task<IActionResult> GrantRolesAsync(
            [FromRoute] long userId,
            [FromBody] GrantRolesDto grantRolesDto
        )
        {
            var result = await _userService.GrantRolesAsync(userId, grantRolesDto.RoleIds);
            var response = new SuccessResponse<List<UserUserRole>, UserAdminController>(
                result,
                "Roles granted successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserBaseResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPatch("user-base/update-user-base/{id}")]
        public async Task<IActionResult> UpdateUserBaseAsync(
              [FromRoute] long id,
              [FromBody] UpdateUserBaseDto updateUserBaseDto
        )
        {
            if (id != updateUserBaseDto.Id)
            {
                throw new AppValidationException("User base ID mismatch!", AppErrorCode.USER_BASE_ID_MISMATCH, 400);
            }
            var userBaseEntity = new UserBase
            {
                Id = updateUserBaseDto.Id,
                UserAccount = updateUserBaseDto.UserAccount ?? " ",
                UserPassword = updateUserBaseDto.Password ?? " ",
                IsTwoFactorEnabled = updateUserBaseDto.IsTwoFactorEnabled ?? -1
            };
            var result = await _userService.UpdateUserBaseAsync(userBaseEntity);
            var response = new SuccessResponse<UserBaseResponse, UserAdminController>(
                result,
                "User base updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-base/delete-user-base/{id}")]
        public async Task<IActionResult> DeleteUserBaseAsync(
        [FromRoute] long id
        )
        {
            var result = await _userService.DeleteUserBaseAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete Successfully",
                "User base deleted successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        // User Menu Endpoints
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserMenuResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-menu/get-by-id/{id}")]
        public async Task<IActionResult> GetUserMenuByIdAsync(
            [FromRoute] long id
        )
        {
            var result = await _userService.GetUserMenuByIdAsync(id);
            var response = new SuccessResponse<UserMenuResponse, UserAdminController>(
                result,
                "User menu retrieved successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserMenuResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-menu/get-by-name/{menuName}")]
        public async Task<IActionResult> GetUserMenuByNameAsync(
            [FromRoute] string menuName
            )
        {
            var result = await _userService.GetUserMenuByMenuNameAsync(menuName);
            var response = new SuccessResponse<UserMenuResponse, UserAdminController>(
                result,
                "User menu retrieved successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserMenuResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-menu/get-by-pid/{id}")]
        public async Task<IActionResult> GetUserMenuByPidAsync(
            [FromRoute] string id
        )
        {
            var result = await _userService.GetUserMenuByMenuPidAsync(id);
            var response = new SuccessResponse<UserMenuResponse, UserAdminController>(
                result,
                "User menu retrieved successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserMenuResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-menu/get-by-prefix/{prefix}")]
        public async Task<IActionResult> GetUserMenuByPrefixAsync(
            [FromRoute] string prefix
        )
        {
            var result = await _userService.GetUserMenuByMenuPrefixAsync(prefix);
            var response = new SuccessResponse<UserMenuResponse, UserAdminController>(
                result,
                "User menu retrieved successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);

        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserMenuResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-menu/get-by-user-created/{user_id}")]
        public async Task<IActionResult> GetUserMenusByUserCreatedAsync(
           [FromRoute] long user_id,
           [FromQuery] int page = 1,
           [FromQuery] int limit = 50,
           [FromQuery] string Field = "CreatedAt",
           [FromQuery] string Order = "desc"
       )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetUserMenuByUserCreatedAsync(user_id, page, limit, sort);
            var response = new SuccessResponse<PaginationResponse<UserMenuResponse>, UserAdminController>(
                result,
                "User menus retrieved successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);

        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserMenuResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-menu/get-list-user-menu")]
        public async Task<IActionResult> GetListUserMenuAsync(
           [FromQuery] int page = 1,
           [FromQuery] int limit = 50,
           [FromQuery] string Field = "CreatedAt",
           [FromQuery] string Order = "desc"
       )
        {
            var sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetAllUserMenusAsync(page, limit, sort);
            var response = new SuccessResponse<PaginationResponse<UserMenuResponse>, UserAdminController>(
                result,
                "User menus retrieved successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);

        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserMenuResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPut("user-menu/update-user-menu/{id}")]
        public async Task<IActionResult> UpdateUserMenuAsync(
            [FromRoute] long id,
           [FromBody] UpdateUserMenuDto updateUserMenuDto
           )
        {
            if (id != updateUserMenuDto.Id)
            {
                throw new AppValidationException("User menu ID mismatch!", AppErrorCode.USER_MENU_ID_MISMATCH, 400);
            }
            UserMenu userMenu = new UserMenu
            {
                Id = updateUserMenuDto.Id,
                MenuName = updateUserMenuDto.MenuName ?? " ",
                MenuPrefix = updateUserMenuDto.MenuPrefix ?? " ",
                MenuPid = updateUserMenuDto.MenuPid ?? " ",
                MenuUrl = updateUserMenuDto.MenuUrl ?? " ",
                UserCreated = updateUserMenuDto.UserCreated ?? 0
            };
            var result = await _userService.UpdateUserMenuAsync(userMenu);
            var response = new SuccessResponse<UserMenuResponse, UserAdminController>(
                result,
                "User menu updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserMenuResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("user-menu/create-user-menu")]
        public async Task<IActionResult> CreateUserMenuAsync(
            [FromBody] UserMenuDto userMenuDto
            )
        {
            UserMenu userMenu = new UserMenu
            {
                MenuName = userMenuDto.MenuName,
                MenuPrefix = userMenuDto.MenuPrefix,
                MenuPid = userMenuDto.MenuPid,
                MenuUrl = userMenuDto.MenuUrl,
                UserCreated = userMenuDto.UserCreated
            };
            var result = await _userService.AddUserMenuAsync(userMenu);
            var response = new SuccessResponse<UserMenuResponse, UserAdminController>(
                result,
                "User menu created successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-menu/delete-user-menu/{id}")]
        public async Task<IActionResult> DeleteUserMenuAsync(
            [FromRoute] long id
            )
        {
            await _userService.DeleteUserMenuAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete Successfully",
                "User menu deleted successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        // Customer endpoints
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<CustomerResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("customer/get-by-id/{id}")]
        public async Task<IActionResult> GetCustomerByIdAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.GetCustomerByIdAsync(id);
            var response = new SuccessResponse<CustomerResponse, UserAdminController>(
                result,
                "Customer fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<CustomerResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("customer/get-by-user-id/{userId}")]
        public async Task<IActionResult> GetCustomerByUserIdAsync(
            [FromRoute] long userId
            )
        {
            var result = await _userService.GetCustomerByUserIdAsync(userId);
            var response = new SuccessResponse<CustomerResponse, UserAdminController>(
                result,
                "Customer fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<CustomerResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("customer/get-by-phone-number/{phone}")]
        public async Task<IActionResult> GetCustomerByPhoneNumberAsync(
            [FromRoute] string phone
            )
        {
            var result = await _userService.GetCustomerByPhoneNumberAsync(phone);
            var response = new SuccessResponse<CustomerResponse, UserAdminController>(
                result,
                "Customer fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<CustomerResponse, UserAdminController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("customer/get-by-email/{email}")]
        public async Task<IActionResult> GetCustomerByEmailAsync(
           [FromRoute] string email
           )
        {
            var result = await _userService.GetCustomerByEmailAsync(email);
            var response = new SuccessResponse<CustomerResponse, UserAdminController>(
                result,
                "Customer fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<CustomerResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("customer/get-list-customer/")]
        public async Task<IActionResult> GetAllCustomerAsync(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc",
            [FromBody] SearchByRequest[]? searchByRequests = null
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetAllCustomersAsync(
                page,
                limit,
                sort,
                searchByRequests ?? new SearchByRequest[] { }
                );
            var response = new SuccessResponse<PaginationResponse<CustomerResponse>, UserAdminController>(
                result,
                "Customer list fetched successfully",
                  (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<CustomerResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("customer/create-customer")]
        public async Task<IActionResult> CreateCustomerAsync(
            [FromBody] CustomerDto customerDto
            )
        {
            Customer customer = new Customer
            {
                FirstName = customerDto.FirstName,
                LastName = customerDto.LastName,
                PhoneNumber = customerDto.PhoneNumber ?? " ",
                Email = customerDto.Email ?? " ",
                Address = customerDto.Address,
                UserId = customerDto.UserId ?? 0
            };
            var result = await _userService.AddCustomerAsync(customer);
            var response = new SuccessResponse<CustomerResponse, UserAdminController>(
                result,
                "Customer created successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<CustomerResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPatch("customer/update-customer/{id}")]
        public async Task<IActionResult> UpdateCustomerAsync(
            [FromRoute] long id,
            [FromBody] UpdateCustomerDto updateCustomerDto
            )
        {
            if (id != updateCustomerDto.Id)
            {
                throw new AppValidationException("Customer ID mismatch!", AppErrorCode.CUSTOMER_ID_MISMATCH, 400);
            }
            var customerEntity = new Customer
            {
                Id = updateCustomerDto.Id,
                FirstName = updateCustomerDto.FirstName ?? " ",
                LastName = updateCustomerDto.LastName ?? " ",
                PhoneNumber = updateCustomerDto.PhoneNumber ?? " ",
                Email = updateCustomerDto.Email ?? " ",
                Address = updateCustomerDto.Address ?? " ",
                UserId = updateCustomerDto.UserId ?? 0
            };
            var result = await _userService.UpdateCustomerAsync(customerEntity);
            var response = new SuccessResponse<CustomerResponse, UserAdminController>(
                result,
                "Customer updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("customer/delete-customer/{id}")]
        public async Task<IActionResult> DeleteCustomerAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.DeleteCustomerAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete Successfully",
                "Customer deleted successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        // address endpoints
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<AddressResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("address/get-by-id/{id}")]
        public async Task<IActionResult> GetAddressByIdAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.GetAddressByIdAsync(id);
            var response = new SuccessResponse<AddressResponse, UserAdminController>(
                result,
                "Address fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<List<AddressResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("address/get-by-user-id/{userId}")]
        public async Task<IActionResult> GetAddressByUserIdAsync(
            [FromRoute] long userId,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
            )
        {
            var sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetAddressByUserIdAsync(userId, sort);
            var response = new SuccessResponse<List<AddressResponse>, UserAdminController>(
                result,
                "Address fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<AddressResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("address/get-list-address/")]
        public async Task<IActionResult> GetAllAddressAsync(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc",
            [FromBody] SearchByRequest[]? searchByRequests = null
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetAllAddressAsync(
                page,
                limit,
                sort,
                searchByRequests ?? new SearchByRequest[] { }
                );
            var response = new SuccessResponse<PaginationResponse<AddressResponse>, UserAdminController>(
                result,
                "Address list fetched successfully",
                  (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<AddressResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("address/create-address")]
        public async Task<IActionResult> CreateAddressAsync(
            [FromBody] AddressDto addressDto
            )
        {
            Address address = new Address
            {
                Ward = addressDto.Ward,
                Street = addressDto.Street ?? " ",
                District = addressDto.District ?? " ",
                City = addressDto.City,
                PostalCode = addressDto.PostalCode,
                Country = addressDto.Country
            };
            var result = await _userService.AddAddressAsync(address);
            var response = new SuccessResponse<AddressResponse, UserAdminController>(
                result,
                "Address created successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<AddressResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPatch("address/update-address/{id}")]
        public async Task<IActionResult> UpdateAddressAsync(
            [FromRoute] long id,
            [FromBody] UpdateAddressDto updateAddressDto
            )
        {
            if (id != updateAddressDto.Id)
            {
                throw new AppValidationException("Address ID mismatch!", AppErrorCode.ADDRESS_ID_MISMATCH, 400);
            }
            var addressEntity = new Address
            {
                Id = updateAddressDto.Id,
                Street = updateAddressDto.Street ?? " ",
                Ward = updateAddressDto.Ward ?? " ",
                District = updateAddressDto.District ?? " ",
                City = updateAddressDto.City ?? " ",
                PostalCode = updateAddressDto.PostalCode ?? " ",
                Country = updateAddressDto.Country ?? " "
            };
            var result = await _userService.UpdateAddressAsync(addressEntity);
            var response = new SuccessResponse<AddressResponse, UserAdminController>(
                result,
                "Address updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireShopOwner")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("address/delete-address/{id}")]
        public async Task<IActionResult> DeleteAddressAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.DeleteAddressAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete Successfully",
                "Address deleted successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        // User Two Factor Authentication Endpoints
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserTwoFactorResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-two-factor/get-by-id/{id}")]
        public async Task<IActionResult> GetUserTwoFactorAuthByIdAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.GetUserTwoFactorByIdAsync(id);
            var response = new SuccessResponse<UserTwoFactorResponse, UserAdminController>(
                result,
                "User two factor authentication fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserTwoFactorResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-two-factor/get-by-user-id/{userId}")]
        public async Task<IActionResult> GetUserTwoFactorAuthByUserIdAsync(
            [FromRoute] long userId
            )
        {
            var result = await _userService.GetUserTwoFactorByUserIdAsync(userId);
            var response = new SuccessResponse<UserTwoFactorResponse, UserAdminController>(
                result,
                "User two factor authentication fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<UserTwoFactorResponse>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-two-factor/get-list-user-two-factor/")]
        public async Task<IActionResult> GetAllUserTwoFactorAuthAsync(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 50,
            [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
            )
        {
            SortByRequest sort = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _userService.GetAllUserTwoFactorsAsync(
                page,
                limit,
                sort
                );
            var response = new SuccessResponse<PaginationResponse<UserTwoFactorResponse>, UserAdminController>(
                result,
                "User two factor authentication list fetched successfully",
                    (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                    _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserTwoFactorResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPut("user-two-factor/create-user-two-factor")]
        public async Task<IActionResult> CreateUserTwoFactorAuthAsync(
            [FromBody] UserTwoFactorDto userTwoFactorDto
            )
        {
            UserTwoFactor userTwoFactor = new UserTwoFactor
            {
                UserId = userTwoFactorDto.UserId,
                TwoFactorAuthSecret = userTwoFactorDto.TwoFactorAuthSecret ?? " ",
                TwoFactorEmail = userTwoFactorDto.TwoFactorEmail ?? " ",
                TwoFactorPhone = userTwoFactorDto.TwoFactorPhone ?? " "
            };
            var result = await _userService.AddUserTwoFactorAsync(userTwoFactor);
            var response = new SuccessResponse<UserTwoFactorResponse, UserAdminController>(
                result,
                "User two factor authentication created successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<UserTwoFactorResponse, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPatch("user-two-factor/update-user-two-factor/{id}")]
        public async Task<IActionResult> UpdateUserTwoFactorAuthAsync(
            [FromRoute] long id,
            [FromBody] UpdateUserTwoFactorDto updateUserTwoFactorDto
            )
        {
            if (id != updateUserTwoFactorDto.Id)
            {
                throw new AppValidationException("User two factor authentication ID mismatch!", AppErrorCode.USER_TWO_FACTOR_ID_MISMATCH, 400);
            }
            var userTwoFactorEntity = new UserTwoFactor
            {
                Id = updateUserTwoFactorDto.Id,
                TwoFactorAuthSecret = updateUserTwoFactorDto.TwoFactorAuthSecret ?? " ",
                TwoFactorAuthType = updateUserTwoFactorDto.TwoFactorAuthType ?? -1,
                TwoFactorIsActive = updateUserTwoFactorDto.TwoFactorIsActive ?? -1,
                TwoFactorEmail = updateUserTwoFactorDto.TwoFactorEmail ?? " ",
                TwoFactorPhone = updateUserTwoFactorDto.TwoFactorPhone ?? " "
            };
            var result = await _userService.UpdateUserTwoFactorAsync(userTwoFactorEntity);
            var response = new SuccessResponse<UserTwoFactorResponse, UserAdminController>(
                result,
                "User two factor authentication updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpDelete("user-two-factor/delete-user-two-factor/{id}")]
        public async Task<IActionResult> DeleteUserTwoFactorAuthAsync(
            [FromRoute] long id
            )
        {
            var result = await _userService.DeleteUserTwoFactorAsync(id);
            var response = new SuccessResponse<string, UserAdminController>(
                "Delete Successfully",
                "User two factor authentication deleted successfully",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        // ==================== PERMISSION MANAGEMENT ENDPOINTS ====================

        /// <summary>
        /// Get user's permissions from database
        /// </summary>
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<string>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [HttpGet("permission/get-user-permissions/{userId}")]
        public async Task<IActionResult> GetUserPermissionsAsync(
            [FromRoute] long userId
        )
        {
            var permissions = await _userService.GetUserPermissionsAsync(userId);
            var response = new SuccessResponse<List<string>, UserAdminController>(
            permissions,
              "User permissions fetched successfully",
            (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                 _logger);
            return Ok(response);
        }

        /// <summary>
        /// Get role's permissions
        /// </summary>
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<List<string>, UserAdminController>), 200)]
        [HttpGet("permission/get-role-permissions/{roleName}")]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        public async Task<IActionResult> GetRolePermissionsAsync(
            [FromRoute] string roleName)
        {
            var permissions = await _userService.GetRolePermissionsAsync(roleName);
            var response = new SuccessResponse<List<string>, UserAdminController>(
             permissions,
              $"Permissions for role '{roleName}' fetched successfully",
               (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
           _logger);
            return Ok(response);
        }

        /// <summary>
        /// Check if user has specific permission
        /// </summary>
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [HttpGet("permission/check/{userId}")]
        public async Task<IActionResult> CheckUserPermissionAsync(
            [FromRoute] long userId,
            [FromQuery] string permissionCode
        )
        {
            var hasPermission = await _userService.HasPermissionAsync(userId, permissionCode);
            var response = new SuccessResponse<string, UserAdminController>(
                "Check user permission successfully",
                $"User has permission '{permissionCode}'",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        /// <summary>
        /// Assign permission to role (SystemAdmin only)
        /// </summary>
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [HttpPost("permission/assign-to-role")]
        public async Task<IActionResult> AssignPermissionToRoleAsync(
            [FromBody] AssignPermissionDto dto
            )
        {
            ValidateAuthentication();

            await _userService.AssignPermissionToRoleAsync(dto.RoleId, dto.PermissionId,1);

            var response = new SuccessResponse<string, UserAdminController>(
                "Permission assigned successfully",
                "Permission has been assigned to role",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        /// <summary>
        /// Remove permission from role (SystemAdmin only)
        /// </summary>
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [HttpDelete("permission/remove-from-role")]
        public async Task<IActionResult> RemovePermissionFromRoleAsync(
            [FromQuery] long roleId,
            [FromQuery] long permissionId,
            [FromServices] IPermissionService permissionService)
        {
            await _userService.RemovePermissionFromRoleAsync(roleId, permissionId);

            var response = new SuccessResponse<string, UserAdminController>(
                "Permission removed successfully",
                "Permission has been removed from role",
                (int)AppSuccessCode.DELETE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        /// <summary>
        /// Get all available permissions (Admin can view)
        /// </summary>
        [Authorize(Policy = "RequireAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<Dictionary<string, List<string>>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [HttpGet("permission/get-all-permissions")]
        public IActionResult GetAllAvailablePermissions()
        {
            // Group permissions by category
            var permissionsByCategory = new Dictionary<string, List<string>>();

            // Get all permission constants from AppPermissions class
            var permissionType = typeof(AppPermissions);
            var fields = permissionType.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

            foreach (var field in fields)
            {
                if (field.FieldType == typeof(string))
                {
                    var permissionCode = field.GetValue(null)?.ToString();
                    if (!string.IsNullOrEmpty(permissionCode))
                    {
                        // Extract category from permission code (e.g., "Permissions.Users.View.All" -> "Users")
                        var parts = permissionCode.Split('.');
                        var category = parts.Length > 1 ? parts[1] : "Other";

                        if (!permissionsByCategory.ContainsKey(category))
                        {
                            permissionsByCategory[category] = new List<string>();
                        }

                        permissionsByCategory[category].Add(permissionCode);
                    }
                }
            }

            var response = new SuccessResponse<Dictionary<string, List<string>>, UserAdminController>(
                permissionsByCategory,
                "All available permissions fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        /// <summary>
        /// Get current user's permissions
        /// </summary>
        [Authorize]
        [ProducesResponseType(typeof(SuccessResponse<List<string>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [HttpGet("permission/my-permissions")]
        public async Task<IActionResult> GetMyPermissionsAsync(
                  [FromServices] IPermissionService permissionService)
        {
            ValidateAuthentication();

            var permissions = await _userService.GetUserPermissionsAsync(CurrentUserId!.Value);

            var response = new SuccessResponse<List<string>, UserAdminController>(
                permissions,
                "Your permissions fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        /// <summary>
        /// Get role-permission mappings overview (SystemAdmin only)
        /// </summary>
        [Authorize(Policy = "RequireSystemAdmin")]
        [ProducesResponseType(typeof(SuccessResponse<Dictionary<string, object>, UserAdminController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [HttpGet("permission/get-role-permission-overview")]
        public async Task<IActionResult> GetRolePermissionOverviewAsync(
            [FromServices] IPermissionService permissionService)
        {
            var overview = new Dictionary<string, object>();

            // Get all roles
            var roles = AppRoles.AllRoles;

            foreach (var role in roles)
            {
                var permissions = await _userService.GetRolePermissionsAsync(role);
                overview[role] = new
                {
                    TotalPermissions = permissions.Count,
                    Permissions = permissions
                };
            }

            var response = new SuccessResponse<Dictionary<string, object>, UserAdminController>(
                overview,
                "Role-permission overview fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
    }
}







