using ShopDev.Application.Interfaces;
using ShopDev.Application.Models;
using ShopDev.Application.Mapper;
using ShopDev.Domain.Entities;
using ShopDev.Application.Services;
using ShopDev.Application.Utils;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using ShopDev.Application.Exceptions; // custom exception
using ShopDev.Application.Shared; // enum codes
namespace ShopDev.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserBaseService _userBaseService;
        private readonly IUserSessionService _userSessionService;
        private readonly ICacheService _cache;
        private readonly IAwsSesEmailService _awsSesEmailService;
        private readonly IUserVerifyService _userVerifyService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        private readonly IUserInfoService _userInfoService;
        public AuthService(
            IUserBaseService userBaseService,
            IUserSessionService userSessionService,
            IConfiguration configuration,
            ILogger<AuthService> logger,
            ICacheService cache,
            IAwsSesEmailService awsSesEmailService,
            IUserVerifyService userVerifyService,
            IUserInfoService userInfoService
            )
        {
            _userBaseService = userBaseService;
            _userSessionService = userSessionService;
            _configuration = configuration;
            _awsSesEmailService = awsSesEmailService;
            _cache = cache;
            _userVerifyService = userVerifyService;
            _userInfoService = userInfoService;
            _logger = logger;
        }
        public async Task<LoginResponse> LoginAsync(
            string username,
            string password,
            string deviceId,
            string ipAddress,
            CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();
            UserBase? userBase = await _userBaseService.GetByUserAcctAsync(username, ct);
            sw.Stop();
            _logger.LogInformation("DB query: {Elapsed}ms", sw.ElapsedMilliseconds);

            if (userBase == null)
            {
                throw new AppValidationException("Invalid username or password.", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }

            sw.Restart();
            bool isPasswordValid = PasswordHelper.VerifyPassword(password, userBase.UserPassword);
            sw.Stop();
            _logger.LogInformation("Password verify: {Elapsed}ms", sw.ElapsedMilliseconds);

            if (!isPasswordValid)
            {
                throw new AppValidationException("Invalid username or password.", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            var key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            sw.Restart();
            List<UserUserRole> userRoles = await _userBaseService.GetUserRolesByUserIdAsync(userBase.Id);
            userBase.UserRoles = userRoles;
            var user = ToUserLoginMapper.toUserLoginMapper(userBase);
            sw.Stop();
            _logger.LogInformation("Mapping: {Elapsed}ms", sw.ElapsedMilliseconds);

            string[] Roles = user.Roles.ToArray();
            long[] shopIds = userBase!.Shops?.Select(s => s.Id).ToArray() ?? Array.Empty<long>();
            sw.Restart();
            var jti = Guid.NewGuid().ToString();
            var token = JwtTokenHelper.GenerateJwtToken(userBase.UserAccount, userBase.Id, Roles, key, issuer, audience, jti, shopIds); // changed userBase.Shops to shopIds
            var rfToken = JwtTokenHelper.GenerateRefreshToken();
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(rfToken)) // updated variable name
            {
                throw new AppValidationException("Failed to generate tokens.", AppErrorCode.TOKEN_GENERATION_FAILED);
            }
            var (ok, refreshToken) = await _userSessionService.CheckLoginOk(userBase.Id, deviceId, ipAddress, rfToken, jti); // updated variable name
            if (ok)
            {
                throw new AppValidationException("User is already logged in on this device.", AppErrorCode.USER_ALREADY_LOGGED_IN, 409);
            }
            sw.Stop();
            _logger.LogInformation("JWT: {Elapsed}ms", sw.ElapsedMilliseconds);

            return new LoginResponse
            {
                Access_Token = token,
                Refresh_Token = refreshToken,
                User = user
            };
        }
        public async Task<bool> CheckUserBaseExist(string userVerifyKey, CancellationToken ct = default)
        {
            UserBase? userFound = await _userBaseService.GetByUserAcctAsync(userVerifyKey);
            return userFound != null;
        }

        public async Task<string> RegisterAsync(string userVerifyKey, string purPose, CancellationToken ct = default)
        {
            // 1. Kiểm tra user đã tồn tại chưa
            bool userFound = await CheckUserBaseExist(userVerifyKey);
            if (userFound)
                throw new AppValidationException("User already exists.", AppErrorCode.USER_EXISTS, 409);

            // 2. Sinh hashKey và userKey
            string hashKey = await GenerateHash.GenerateHashAsync(userVerifyKey);
            string userKey = "register:otp:" + hashKey;
            // 3. Kiểm tra OTP đã tồn tại chưa
            var otpFound = await _cache.GetAsync<int?>(userKey);
            if (otpFound.HasValue)
            {
                await _cache.RemoveAsync(userKey);
                throw new AppValidationException("User already registered, please check your email.", AppErrorCode.USER_ALREADY_REGISTERED, 409);
            }

            // 4. Sinh OTP
            int otp = purPose == "TEST_USER" ? 123456 : GenerateOtp.Generate();

            // 5. Lưu OTP vào cache (15 phút)
            bool setOtp = await _cache.SetResponseAsync(userKey, otp, TimeSpan.FromMinutes(15));

            if (!setOtp)
            {
                throw new AppValidationException("Set OTP to cache failed.", AppErrorCode.OTP_NOT_FOUND, 404);
            }
            // 6. Gửi email OTP
            if (purPose != "TEST_USER")
            {
                bool sendEmail = await _awsSesEmailService.SendEmailAsync(
                     userVerifyKey,
                    "Verify your email",
                    $"Your OTP is: {otp}. It is valid for 15 minutes."
                 );
                if (!sendEmail)
                {
                    await _cache.RemoveAsync(userKey);
                    throw new AppValidationException("Send verify email failed.", AppErrorCode.SEND_EMAIL_FAILED, 400);
                }
            }

            // 7. Lưu hoặc cập nhật UserVerify
            var userVerify = await _userVerifyService.GetByVerifyKeyAsync(userVerifyKey, ct);
            if (userVerify != null)
            {
                userVerify.VerifyOtp = otp.ToString();
                userVerify.VerifyKeyHash = hashKey;
                await _userVerifyService.UpdateAsync(userVerify, ct);
            }
            else
            {
                await _userVerifyService.AddAsync(new UserVerify
                {
                    VerifyOtp = otp.ToString(),
                    VerifyKey = userVerifyKey,
                    VerifyType = 1, // Email verify
                    VerifyKeyHash = hashKey
                }, ct);
            }

            if (purPose == "TEST_USER")
            {
                int otpInCache = await _cache.GetAsync<int>(userKey);
                _logger.LogInformation("Set OTP in cache: {Otp}, Key: {Key}", otpInCache, userKey);
                return "OTP for TEST_USER is " + otp.ToString();
            }

            return "OTP sent to email successfully.Please check your email.";
        }
        public async Task<string> VerifyOtpAsync(string verifyOtp, string userVerifyKey, CancellationToken ct = default)
        {
            // 1. Lấy UserVerify từ cache
            _logger.LogInformation("Verify OTP for userVerifyKey: {UserVerifyKey}", userVerifyKey);
            string hashKey = await GenerateHash.GenerateHashAsync(userVerifyKey);
            string userKey = "register:otp:" + hashKey;
            var cachedOtp = await _cache.GetAsync<int?>(userKey);
            _logger.LogInformation("Get OTP from cache: {Otp}, Key: {Key}", cachedOtp, userKey);
            if (!cachedOtp.HasValue)
            {
                throw new AppValidationException("OTP expired or not found.", AppErrorCode.OTP_NOT_FOUND, 404);
            }
            // 2. So sánh OTP
            if (cachedOtp.ToString() != verifyOtp)
            {
                throw new AppValidationException("Invalid OTP.", AppErrorCode.OTP_INVALID, 400);
            }
            var userVerify = await _userVerifyService.GetByVerifyKeyAsync(userVerifyKey, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("User verify not found.", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            if (userVerify.IsVerified == 1)
            {
                throw new AppValidationException("User already verify otp", AppErrorCode.OTP_ALREADY_VERIFIED, 409);
            }
            // 3. Xoà OTP khỏi cache
            await _cache.RemoveAsync(userKey);
            // 4. Cập nhật trạng thái đã xác thực
            userVerify.IsVerified = 1;
            userVerify.VerifyOtp = " "; // Xoà OTP sau khi xác thực
            userVerify.UpdatedAt = DateTime.UtcNow;
            await _userVerifyService.UpdateAsync(userVerify, ct);
            // 4. Trả về kết quả
            return userVerify.VerifyKeyHash;

        }
        public async Task<string> UpdatePasswordRegisterAsync(string token, string password, string confirmPassword, CancellationToken ct = default)
        {
            //1 .check token password
            if (password != confirmPassword)
            {
                throw new AppValidationException("Password and Confirm Password do not match.", AppErrorCode.PASSWORD_NOT_MATCH, 400);
            }
            // Lấy UserVerify từ token
            var userVerify = await _userVerifyService.GetByVerifyKeyHashAsync(token, ct);
            if (userVerify == null || userVerify.IsVerified != 1)
            {
                throw new AppValidationException("Invalid or unverified token.", AppErrorCode.TOKEN_INVALID, 400);
            }
            // Hash password
            string hashedPassword = PasswordHelper.HashPassword(password);
            // check user exist
            var userFound = await _userBaseService.GetByUserAcctAsync(userVerify.VerifyKey);
            if (userFound != null)
            {
                throw new AppValidationException("User already exists.", AppErrorCode.USER_EXISTS, 409);
            }
            // Tạo UserBase mới và gán roles mặc định

            UserBase newUser = new UserBase
            {
                UserAccount = userVerify.VerifyKey,
                UserPassword = hashedPassword
            };
            List<string> roleNames = new List<string>();
            roleNames.Add("Customer"); // role user default
            var result = await _userBaseService.CreateWithRoles(newUser, roleNames);
            if (result == null)
            {
                throw new AppValidationException("Create User failed.", AppErrorCode.CREATE_USER_FAILED, 400);
            }
            return "Update Password and Register Successfully";
        }
        public async Task<string> LogOutAsync(long userId, string deviceId, CancellationToken ct = default)
        {
            var result = await _userSessionService.LogoutAsync(userId, deviceId, ct);
            if (!result)
            {
                throw new AppValidationException("Logout failed.", AppErrorCode.LOGOUT_USER_FAILED, 400);
            }
            return "Logout successfully";
        }
        public async Task<(bool ok, UserSession userSession)> VerifyRefreshTokenAsync(long userId, string refreshToken, string deviceId, CancellationToken ct = default)
        {
            var userSession = await _userSessionService.GetByDeviceIdAsync(userId, deviceId, ct);
            Console.WriteLine("User Session Retrieved: " + (userSession != null ? "Found" : "Not Found"));
            if (userSession == null || userSession.IsRevoked || userSession.ExpireAt <= DateTime.UtcNow || userSession.RefreshToken != refreshToken)
            {
                throw new AppValidationException("Invalid refresh token.", AppErrorCode.TOKEN_INVALID, 400);
            }
            return (true, userSession);
        }
        public async Task<(string token, bool updateCookie)> RefreshTokenAsync(UserSession userSesstion, string ipAddress, CancellationToken ct = default)
        {
            // Tạo access token mới
            var userBase = await _userBaseService.GetByIdAsync(userSesstion.UserId, ct);
            if (userBase == null)
            {
                throw new AppValidationException("User not found.", AppErrorCode.USER_NOT_FOUND, 404);
            }
            List<UserUserRole> userRoles = await _userBaseService.GetUserRolesByUserIdAsync(userBase.Id);
            userBase.UserRoles = userRoles;
            var user = ToUserLoginMapper.toUserLoginMapper(userBase);
            string[] Roles = user.Roles.ToArray();
            var key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];
            string jti = Guid.NewGuid().ToString();
            long[] shopIds = userBase!.Shops?.Select(s => s.Id).ToArray() ?? Array.Empty<long>();
            string newAccessToken = JwtTokenHelper.GenerateJwtToken(userBase.UserAccount,userBase.Id, Roles, key, issuer, audience, jti, shopIds);
            if (string.IsNullOrEmpty(newAccessToken))
            {
                throw new AppValidationException("Failed to generate access token.", AppErrorCode.TOKEN_GENERATION_FAILED);
            }
            // Cập nhật thông tin phiên làm việc
            bool updateCookie = false;
            if ((DateTime.UtcNow - userSesstion.ExpireAt) < TimeSpan.FromHours(1))
            {
                userSesstion.ExpireAt = DateTime.Now.AddDays(7);
                updateCookie = true;
            }
            userSesstion.LastUsedAt = DateTime.UtcNow;
            userSesstion.IpAddress = ipAddress;
            userSesstion.Jti = jti;
            await _userSessionService.UpdateAsync(userSesstion, ct);
            return (newAccessToken, updateCookie);
        }
        public async Task<string> ResendVerifyEmail(string userVerifyKey, string purPose, CancellationToken ct = default)
        {
            // Kiểm tra user đã tồn tại chưa
            bool userFound = await CheckUserBaseExist(userVerifyKey);
            if (userFound)
                throw new AppValidationException("User already exists.", AppErrorCode.USER_EXISTS, 409);
            // Lấy UserVerify
            var userVerify = await _userVerifyService.GetByVerifyKeyAsync(userVerifyKey, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("User verify not found.", AppErrorCode.USER_VERIFY_NOT_FOUND, 404);
            }
            if (userVerify.IsVerified == 1)
            {
                throw new AppValidationException("User already verify otp", AppErrorCode.OTP_ALREADY_VERIFIED, 409);
            }
            // Sinh OTP mới
            int otp = purPose == "TEST_USER" ? 123456 : GenerateOtp.Generate();
            // Lưu OTP vào cache (15 phút)
            string userKey = "register:otp:" + userVerify.VerifyKeyHash;
            bool setOtp = await _cache.SetResponseAsync(userKey, otp, TimeSpan.FromMinutes(15));
            if (!setOtp)
            {
                throw new AppValidationException("Set OTP to cache failed.", AppErrorCode.SET_OTP_FAILED, 404);

            }
            // Gửi email OTP
            if (purPose != "TEST_USER")
            {
                bool sendEmail = await _awsSesEmailService.SendEmailAsync(
                     userVerifyKey,
                    "Verify your email",
                    $"Your OTP is: {otp}. It is valid for 15 minutes."
                 );
                if (!sendEmail)
                {
                    await _cache.RemoveAsync(userKey);
                    throw new AppValidationException("Send verify email failed.", AppErrorCode.SEND_EMAIL_FAILED, 400);
                }
            }
            // Cập nhật OTP trong UserVerify
            userVerify.VerifyOtp = otp.ToString();
            userVerify.UpdatedAt = DateTime.UtcNow;
            await _userVerifyService.UpdateAsync(userVerify, ct);
            if (purPose == "TEST_USER")
            {
                int otpInCache = await _cache.GetAsync<int>(userKey);
                _logger.LogInformation("Set OTP in cache: {Otp}, Key: {Key}", otpInCache, userKey);
                return "OTP for TEST_USER is " + otpInCache.ToString();
            }
            return "OTP sent to email successfully. Please check your email.";
        }
        public async Task<string> ForgotPasswordAsync(string email, string purPose, CancellationToken ct = default)
        {
            // Kiểm tra user tồn tại
            var userBase = await _userBaseService.GetByUserAcctAsync(email);
            if (userBase == null)
            {
                throw new AppValidationException("User not found.", AppErrorCode.USER_NOT_FOUND, 404);
            }
            // generate opt
            int otp = purPose == "TEST_USER" ? 123456 : GenerateOtp.Generate();
            // Lưu OTP vào cache (15 phút)
            string hashKey = await GenerateHash.GenerateHashAsync(email);
            string userKey = "forgot_password:otp:" + hashKey;
            bool setOtp = await _cache.SetResponseAsync(userKey, otp, TimeSpan.FromMinutes(15));
            if (!setOtp)
            {
                throw new AppValidationException("Set OTP to cache failed.", AppErrorCode.SET_OTP_FAILED, 404);

            }
            // Gửi email OTP
            if (purPose != "TEST_USER")
            {
                bool sendEmail = await _awsSesEmailService.SendEmailAsync(
                     email,
                    "Reset your password",
                    $"Your OTP is: {otp}. It is valid for 15 minutes."
                 );
                if (!sendEmail)
                {
                    await _cache.RemoveAsync(userKey);
                    throw new AppValidationException("Send verify email failed.", AppErrorCode.SEND_EMAIL_FAILED, 400);
                }
            }
            if (purPose == "TEST_USER")
            {
                int otpInCache = await _cache.GetAsync<int>(userKey);
                _logger.LogInformation("Set OTP in cache: {Otp}, Key: {Key}", otpInCache, userKey);
                return "OTP for TEST_USER is " + otpInCache.ToString();
            }
            return "OTP sent to email successfully. Please check your email.";

        }
        public async Task<string> VerifyForgotPasswordOtpAsync(string verifyOtp, string userVerifyKey, CancellationToken ct = default)
        {
            // Lấy OTP từ cache
            string hashKey = await GenerateHash.GenerateHashAsync(userVerifyKey);
            string userKey = "forgot_password:otp:" + hashKey;
            var cachedOtp = await _cache.GetAsync<int?>(userKey);
            if (!cachedOtp.HasValue)
            {
                throw new AppValidationException("OTP expired or not found.", AppErrorCode.OTP_NOT_FOUND, 404);
            }
            // So sánh OTP
            if (cachedOtp.ToString() != verifyOtp)
            {
                throw new AppValidationException("Invalid OTP.", AppErrorCode.OTP_INVALID, 400);
            }
            // Xoà OTP khỏi cache
            await _cache.RemoveAsync(userKey);
            return hashKey;
        }
        public async Task<string> UpdatePassWordAsync(string token, string password, string confirmPassword, CancellationToken ct = default)
        {
            //1 .check token password
            if (password != confirmPassword)
            {
                throw new AppValidationException("Password and Confirm Password do not match.", AppErrorCode.PASSWORD_NOT_MATCH, 400);
            }
            // Lấy UserVerify từ token
            var userVerify = await _userVerifyService.GetByVerifyKeyHashAsync(token, ct);
            if (userVerify == null)
            {
                throw new AppValidationException("Invalid token.", AppErrorCode.TOKEN_INVALID, 400);
            }
            // Hash password
            string hashedPassword = PasswordHelper.HashPassword(password);
            // Lấy UserBase
            var userBase = await _userBaseService.GetByUserAcctAsync(userVerify.VerifyKey);
            if (userBase == null)
            {
                throw new AppValidationException("User not found.", AppErrorCode.USER_NOT_FOUND, 404);
            }
            // Cập nhật mật khẩu mới
            userBase.UserPassword = hashedPassword;
            userBase.UpdatedAt = DateTime.UtcNow;
            await _userBaseService.UpdateAsync(userBase, ct);
            return "Update Password Successfully";
        }

    }

}
