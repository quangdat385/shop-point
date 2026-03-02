namespace ShopDev.Api.Controllers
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

    [ApiController]
    [Route("api/v1/client/users")]
    [Authorize]
    public class UserController : BaseApiController
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;
        private readonly IConnectionManager _connectionManager;
        public UserController(IUserService userService, ILogger<UserController> logger, IConnectionManager connectionManager)
        {
            _userService = userService;
            _logger = logger;
            _connectionManager = connectionManager;
        }
        /// <summary>
        /// Search users by nickname for add friend feature
        /// Returns only public info: Id, Nickname, Avatar, State
        /// </summary>
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserSearchResponse>, UserController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [HttpGet("search/by-nickname")]
        public async Task<IActionResult> SearchUsersByNickname(
            [FromQuery] string nickname,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10,
            [FromQuery] bool excludeSelf = true // Thêm option để có thể bỏ qua việc loại bỏ chính mình
        )
        {
            var result = await _userService.SearchUsersByNicknameAsync(nickname, page, limit);

            // Loại bỏ chính user đang search khỏi kết quả (nếu excludeSelf = true)
            if (excludeSelf)
            {
                result = result.Where(u => u.Id != CurrentUserId).ToList();
            }

            var response = new SuccessResponse<List<UserSearchResponse>, UserController>(
                result,
                "Users found successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }

        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<UserInfoResponse, UserController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("user-info/get-by-id/{id}")]
        public async Task<IActionResult> GetUserInfoById(
            [FromRoute] long id
       )
        {
            if (id != CurrentUserId)
            {
                ThrowForbidden("You don't have permission to retrieve this resource!");
            }
            var result = await _userService.GetUserInfByIdAsync(id);
            var response = new SuccessResponse<UserInfoResponse, UserController>(
                result,
                "User info retrieved successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<UserInfoResponse, UserController>), 200)]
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
            if (id != updateUserInfoDto.Id && id != CurrentUserId)
            {
                throw new AppValidationException("User info ID mismatch!", AppErrorCode.USER_INFO_ID_MISMATCH, 400);
            }
            var userEntity = new UserInfo
            {
                Id = updateUserInfoDto.Id,
                UserNickname = updateUserInfoDto.UserNickname ?? " ",
                UserAvatar = updateUserInfoDto.UserAvatar ?? " ",
                UserState = updateUserInfoDto.UserState ?? -1,
                UserGender = updateUserInfoDto.UserGender ?? -1,
                UserMobile = updateUserInfoDto.UserMobile ?? " ",
                UserBirthday = updateUserInfoDto.UserBirthday ?? default,
                UserEmail = updateUserInfoDto.UserEmail ?? " ",
                UserIsAuthentication = updateUserInfoDto.UserIsAuthentication
            };
            var result = await _userService.UpdateUserInfoAsync(userEntity, false);
            var response = new SuccessResponse<UserInfoResponse, UserController>(
                result,
                "User info updated successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<List<UserUserRoleResponse>, UserController>), 200)]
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
            var response = new SuccessResponse<List<UserUserRoleResponse>, UserController>(
                result,
                "User roles fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<PaginationResponse<GroupResponse>, UserController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("groups/get-user-groups/{userId}")]
        public async Task<IActionResult> GetUserGroupsAsync(
            [FromRoute] long userId,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10,
             [FromQuery] string Field = "CreatedAt",
            [FromQuery] string Order = "desc"
        )
        {
            var sortOptions = new SortByRequest
            {
                Field = Field,
                Order = Order
            };
            var result = await _connectionManager.GetGroupsByUserIdAsync(userId, sortOptions, page, limit);
            var response = new SuccessResponse<PaginationResponse<GroupResponse>, UserController>(
                result,
                "User groups fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);

        }
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<List<MessageResponse>, UserController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpGet("messages/get-messages-by-group-id/{groupId}")]
        public async Task<IActionResult> GetUserMessagesAsync(
            [FromRoute] long groupId,
             [FromQuery] int page = 1,
            [FromQuery] int limit = 10
        )
        {
            var result = await _connectionManager.GetMessagesByGroupIdAsync(groupId, page, limit);
            var response = new SuccessResponse<List<MessageResponse>, UserController>(
                result,
                "User messages fetched successfully",
                (int)AppSuccessCode.GET_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);

        }
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<GroupResponse, UserController>), 201)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("groups/create-new-group")]
        public async Task<IActionResult> CreateNewGroupAsync(
            [FromBody] GroupRequestDto groupRequestDto
            )
        {
            var groupEntity = new Group
            {
                Title = groupRequestDto.Title,
                Description = groupRequestDto.Description,
                Type = groupRequestDto.Type,
                Background = groupRequestDto.Background,
                Emoji = groupRequestDto.Emoji
            };
            var result = await _connectionManager.AddGroupAsync(groupEntity);
            var response = new SuccessResponse<GroupResponse, UserController>(
                result,
                "New group created successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Created(string.Empty, response);
        }
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<GroupUserResponse, UserController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("groups/add-user-to-group")]
        public async Task<IActionResult> AddUserToGroupAsync(
            [FromBody] GroupUserRequestDto groupUserRequestDto
            )
        {
            GroupUser groupUser = new GroupUser
            {
                GroupId = groupUserRequestDto.GroupId,
                UserId = groupUserRequestDto.UserId,
                NickName = groupUserRequestDto.NickName,
                Avatar = groupUserRequestDto.Avatar,
                IsDeleted = groupUserRequestDto.IsDeleted ?? false
            };
            var result = await _connectionManager.AddUserToGroupAsync(groupUser);
            var response = new SuccessResponse<GroupUserResponse, UserController>(
                result,
                "User added to group successfully",
                (int)AppSuccessCode.CREATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(SuccessResponse<string, UserController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 403)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [HttpPost("groups/remove-user-to-group")]
        public async Task<IActionResult> RemoveUserToGroupAsync(
            [FromQuery] long groupId,
            [FromQuery] long userId
            )
        {
            await _connectionManager.RemoveUserFromGroup(groupId, userId);
            var response = new SuccessResponse<string, UserController>(
                "Remove user to group successfully",
                "User removed to group successfully",
                (int)AppSuccessCode.UPDATE_RESOURCE_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
    }
}
