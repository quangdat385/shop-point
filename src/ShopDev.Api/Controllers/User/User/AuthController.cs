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
    using ShopDev.Api.Filers;

    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(SuccessResponse<LoginResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto loginRequest,
            [FromHeader(Name = "X-Device-Id")] string deviceId = "783151"
        )
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            LoginResponse result = await _authService.LoginAsync(loginRequest.Username, loginRequest.Password, deviceId, ipAddress);
            // Set refresh token vào cookie (ví dụ, HttpOnly, Secure)
            Response.Cookies.Append(
                "refresh_token",
                result.Refresh_Token,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true, // chỉ nên true nếu dùng HTTPS
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                }
            );
            var response = new SuccessResponse<LoginResponse, AuthController>(
                result,
                "Login successful",
                (int)AppSuccessCode.USER_LOGGED_IN_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("register")]
        [ProducesResponseType(typeof(SuccessResponse<StringMessageResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            [FromBody] ResisterRequestDto registerRequest
        )
        {
            string result = await _authService.RegisterAsync(registerRequest.UserVerifyKey, registerRequest.UserPurpose);
            var responseMessage = new StringMessageResponse(result);
            var response = new SuccessResponse<StringMessageResponse, AuthController>(
                responseMessage,
                "Registration successful", // change back to original message
                (int)AppSuccessCode.USER_REGISTERED_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("verify-otp")]
        [ProducesResponseType(typeof(SuccessResponse<VerifyTokenResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyOtp(
            [FromBody] VerifyOtpRequestDto verifyOtpRequest
        )
        {
            string result = await _authService.VerifyOtpAsync(
                verifyOtpRequest.VerifyOtp,
                verifyOtpRequest.VerifyKey
            );
            var data = new VerifyTokenResponse(result);
            var response = new SuccessResponse<VerifyTokenResponse, AuthController>(
                data,
                "OTP verification successful",
                (int)AppSuccessCode.VERIFY_OTP_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("update-password-register")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(SuccessResponse<StringMessageResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        public async Task<IActionResult> UpdatePasswordRegister(
            [FromBody] UpdatePassWordRegisterDto updatePassWordRegisterDto
        )
        {
            string result = await _authService.UpdatePasswordRegisterAsync(
                updatePassWordRegisterDto.Token,
                updatePassWordRegisterDto.Password,
                updatePassWordRegisterDto.ConfirmPassword
            );
            var data = new StringMessageResponse(result);
            var response = new SuccessResponse<StringMessageResponse, AuthController>(
                data,
                "Password update successful", // changed to a more generic message
                (int)AppSuccessCode.PASSWORD_RESET_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("logout")]
        [Authorize(Policy = "RequireCustomer")]
        [ProducesResponseType(typeof(void), 204)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 401)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        public async Task<IActionResult> Logout(
            [FromHeader(Name = "X-Device-Id")] string deviceId,
            [FromHeader(Name = "X-User-Id")] long userId
        )
        {
            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            await _authService.LogOutAsync(userId, deviceId);
            // Xoá refresh token trong cookie
            Response.Cookies.Delete("refresh_token");
            return NoContent(); // fix: invoke method
        }
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        [AuthRefreshTokenCheck]
        [ProducesResponseType(typeof(SuccessResponse<VerifyTokenResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        public async Task<IActionResult> RefreshToken(
            [FromHeader(Name = "X-Device-Id")] string deviceId,
            [FromHeader(Name = "X-User-Id")] long userId
        )
        {
            // lấy userSession từ http context
            var userSession = HttpContext.Items["user_session"] as UserSession
                ?? throw new InvalidOperationException("User session not found in HttpContext.");

            string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";


            // Làm mới token
            var (token, updateCookie) = await _authService.RefreshTokenAsync(userSession, ipAddress);
            // Cập nhật lại refresh token trong cookie nếu cần
            if (updateCookie)
            {
                Response.Cookies.Append(
                    "refresh_token",
                    userSession.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = DateTimeOffset.UtcNow.AddDays(30)
                    }
                );
            }

            var result = new VerifyTokenResponse(token);

            var response = new SuccessResponse<VerifyTokenResponse, AuthController>(
                result,
                "Token refreshed successfully",
                (int)AppSuccessCode.TOKEN_REFRESHED_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("resend-verify-email")]
        [ProducesResponseType(typeof(SuccessResponse<StringMessageResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [AllowAnonymous]
        public async Task<IActionResult> ResendVerifyEmail(
            [FromBody] ResisterRequestDto resendVerifyEmailDto
            )
        {
            string result = await _authService.ResendVerifyEmail(resendVerifyEmailDto.UserVerifyKey, resendVerifyEmailDto.UserPurpose);
            var data = new StringMessageResponse(result);
            var response = new SuccessResponse<StringMessageResponse, AuthController>(
                data,
                "Email verification sent successfully",
                (int)AppSuccessCode.SEND_OTP_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(SuccessResponse<StringMessageResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordRequestDto forgotPasswordRequestDto
            )
        {
            string result = await _authService.ForgotPasswordAsync(forgotPasswordRequestDto.Email, forgotPasswordRequestDto.Purpose);
            var data = new StringMessageResponse(result);
            var response = new SuccessResponse<StringMessageResponse, AuthController>(
                data,
                "Forgot password process initiated successfully",
                (int)AppSuccessCode.SEND_OTP_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("update-password")]
        [ProducesResponseType(typeof(SuccessResponse<StringMessageResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [AllowAnonymous]
        public async Task<IActionResult> UpdatePassword(
            [FromBody] UpdatePassWordRegisterDto updatePassWordDto
            )
        {
            string result = await _authService.UpdatePassWordAsync(
                updatePassWordDto.Token,
                updatePassWordDto.Password,
                updatePassWordDto.ConfirmPassword
            );
            var data = new StringMessageResponse(result);
            var response = new SuccessResponse<StringMessageResponse, AuthController>(
                data,
                "Password updated successfully",
                (int)AppSuccessCode.PASSWORD_RESET_SUCCESSFULLY,
                _logger);
            return Ok(response);
        }
        [HttpPost("verify-forgot-password-otp")]
        [ProducesResponseType(typeof(SuccessResponse<VerifyTokenResponse, AuthController>), 200)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 400)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 404)]
        [ProducesResponseType(typeof(ErrorResponse<string>), 500)]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyForgotPasswordOtp(
            [FromBody] VerifyOtpRequestDto verifyOtpRequest
            )
        {
            string result = await _authService.VerifyForgotPasswordOtpAsync(verifyOtpRequest.VerifyOtp, verifyOtpRequest.VerifyKey);
            var data = new VerifyTokenResponse(result);
            var response = new SuccessResponse<VerifyTokenResponse, AuthController>(
                data,
                "Forgot password OTP verified successfully",
                (int)AppSuccessCode.OTP_VERIFIED_SUCCESSFULLY,
                _logger);
            return Ok(response);

        }
    }
}
