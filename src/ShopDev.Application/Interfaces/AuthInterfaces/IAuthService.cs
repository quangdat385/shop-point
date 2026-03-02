using ShopDev.Application.Models;
using ShopDev.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace ShopDev.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(string username, string password, string deviceId,string ipAddress, CancellationToken ct = default);
        Task<string> RegisterAsync(string userVerifyKey,string purPose,CancellationToken ct = default);
        Task<bool> CheckUserBaseExist(string userVerifyKey,CancellationToken ct = default);
        Task<string> VerifyOtpAsync(string verifyOtp, string userVerifyKey, CancellationToken ct = default);
        Task<string> UpdatePasswordRegisterAsync(string token, string password, string confirmPassword, CancellationToken ct = default);
        Task<string> LogOutAsync(long userId, string deviceId, CancellationToken ct = default);
        Task<(bool ok, UserSession userSession)> VerifyRefreshTokenAsync(long userId, string refreshToken, string deviceId, CancellationToken ct = default);
        Task<(string token,bool updateCookie)> RefreshTokenAsync(UserSession userSession,string ipAddress, CancellationToken ct = default);
        Task<string> ResendVerifyEmail(string userVerifyKey,string purPose, CancellationToken ct = default);
        Task<string> ForgotPasswordAsync(string email,string purPose, CancellationToken ct = default);
        Task<string> VerifyForgotPasswordOtpAsync(string verifyOtp, string userVerifyKey, CancellationToken ct = default);
        Task<string> UpdatePassWordAsync(string token, string password, string confirmPassword, CancellationToken ct = default);
    }
}
